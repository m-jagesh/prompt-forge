using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PromptVault.Application.Interfaces;
using PromptVault.Application.Services;
using PromptVault.Domain.Entities;
using PromptVault.Domain.Repositories;
using Prometheus;

namespace PromptVault.Infrastructure.BackgroundServices;

/// <summary>
/// Background service that processes the email queue with retry logic.
/// Polls every 30 seconds and processes emails in batches.
/// </summary>
public class EmailQueueProcessor : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<EmailQueueProcessor> _logger;

    // Processing configuration
    private const int PollingIntervalSeconds = 30;
    private const int BatchSize = 10;
    private const int MaxRetryAttempts = 3;

    // Prometheus metrics
    private static readonly Counter EmailOperationsCounter = Metrics.CreateCounter(
        "pv_email_operations_total",
        "Total number of email operations",
        new CounterConfiguration { LabelNames = new[] { "operation", "status" } }
    );

    private static readonly Gauge EmailQueueDepthGauge = Metrics.CreateGauge(
        "pv_email_queue_depth",
        "Current number of emails pending in the queue",
        new GaugeConfiguration { LabelNames = new[] { "priority" } }
    );

    private static readonly Histogram EmailProcessingDuration = Metrics.CreateHistogram(
        "pv_email_processing_duration_seconds",
        "Email processing duration in seconds",
        new HistogramConfiguration
        {
            Buckets = Histogram.ExponentialBuckets(0.1, 2, 10) // 100ms to ~100s
        }
    );

    public EmailQueueProcessor(
        IServiceProvider serviceProvider,
        ILogger<EmailQueueProcessor> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Email Queue Processor started. Polling interval: {Interval}s, Batch size: {BatchSize}",
            PollingIntervalSeconds, BatchSize);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessEmailQueueAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing email queue");
            }

            // Wait before next poll
            await Task.Delay(TimeSpan.FromSeconds(PollingIntervalSeconds), stoppingToken);
        }

        _logger.LogInformation("Email Queue Processor stopped");
    }

    /// <summary>
    /// Processes a batch of pending emails from the queue.
    /// </summary>
    private async Task ProcessEmailQueueAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var emailQueueService = scope.ServiceProvider.GetRequiredService<EmailQueueService>();
        var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();
        var emailQueueRepository = scope.ServiceProvider.GetRequiredService<IEmailQueueRepository>();
        var emailHistoryRepository = scope.ServiceProvider.GetRequiredService<IEmailHistoryRepository>();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        // Get pending emails
        var pendingEmails = await emailQueueService.GetPendingEmailsAsync(BatchSize, cancellationToken);

        if (pendingEmails.Count == 0)
        {
            return; // Nothing to process
        }

        // Update queue depth metrics by priority
        UpdateQueueDepthMetrics(pendingEmails);

        _logger.LogInformation("Processing {Count} pending emails", pendingEmails.Count);

        foreach (var email in pendingEmails)
        {
            if (cancellationToken.IsCancellationRequested)
            {
                break;
            }

            // Add structured logging context for this email
            using (_logger.BeginScope(new Dictionary<string, object>
            {
                ["EmailId"] = email.Id,
                ["EmailType"] = email.TemplateName ?? "Unknown",
                ["RecipientUserId"] = email.RecipientUserId ?? "Anonymous",
                ["Priority"] = email.Priority,
                ["RetryCount"] = email.RetryCount
            }))
            {
                await ProcessSingleEmailAsync(
                    email,
                    emailService,
                    emailQueueRepository,
                    emailHistoryRepository,
                    unitOfWork,
                    cancellationToken
                );
            }
        }
    }

    /// <summary>
    /// Processes a single email with retry logic and history tracking.
    /// </summary>
    private async Task ProcessSingleEmailAsync(
        EmailQueue email,
        IEmailService emailService,
        IEmailQueueRepository emailQueueRepository,
        IEmailHistoryRepository emailHistoryRepository,
        IUnitOfWork unitOfWork,
        CancellationToken cancellationToken)
    {
        var startTime = DateTime.UtcNow;
        try
        {
            // Mark as sending
            email.MarkAsSending();
            emailQueueRepository.Update(email);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            EmailOperationsCounter.WithLabels("sending", "started").Inc();

            _logger.LogDebug("Sending email to {Recipient} with subject '{Subject}'", 
                email.RecipientEmail, email.Subject);

            // Send email
            var emailMessage = new Application.DTOs.EmailMessage
            {
                To = email.RecipientEmail,
                Subject = email.Subject,
                BodyHtml = email.BodyHtml,
                BodyText = email.BodyText,
                IsHighPriority = email.Priority > 0
            };

            await emailService.SendEmailAsync(emailMessage, cancellationToken);

            // Mark as sent
            email.MarkAsSent();
            emailQueueRepository.Update(email);

            // Add to history
            var history = EmailHistory.CreateSuccess(
                email.RecipientEmail,
                email.Subject,
                email.TemplateName,
                email.RecipientUserId
            );
            await emailHistoryRepository.AddAsync(history, cancellationToken);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            // Record success metrics
            var duration = (DateTime.UtcNow - startTime).TotalSeconds;
            EmailProcessingDuration.Observe(duration);
            EmailOperationsCounter.WithLabels("sent", "success").Inc();

            _logger.LogInformation("Email sent successfully to {Recipient} with status {Status}",
                email.RecipientEmail, "Sent");
        }
        catch (Exception ex)
        {
            EmailOperationsCounter.WithLabels("sent", "failure").Inc();

            _logger.LogError(ex, "Failed to send email to {Recipient} (Attempt {Attempt}/{MaxAttempts})",
                email.RecipientEmail, email.RetryCount, MaxRetryAttempts);

            // Handle failure
            if (email.RetryCount >= MaxRetryAttempts)
            {
                // Permanent failure
                email.MarkAsFailed($"Max retry attempts ({MaxRetryAttempts}) exceeded. Last error: {ex.Message}");
                emailQueueRepository.Update(email);

                // Add to history
                var history = EmailHistory.CreateFailure(
                    email.RecipientEmail,
                    email.Subject,
                    email.TemplateName,
                    ex.Message,
                    null,
                    email.RecipientUserId
                );
                await emailHistoryRepository.AddAsync(history, cancellationToken);

                EmailOperationsCounter.WithLabels("failed", "permanent").Inc();

                _logger.LogWarning("Email marked as permanently failed after {MaxAttempts} attempts with status {Status}",
                    MaxRetryAttempts, "Failed");
            }
            else
            {
                // Requeue for retry with exponential backoff
                email.LastErrorMessage = ex.Message;
                email.RequeueForRetry();
                emailQueueRepository.Update(email);

                EmailOperationsCounter.WithLabels("queued", "retry").Inc();

                _logger.LogInformation("Email requeued for retry with status {Status}. Next attempt: {NextAttempt}",
                    "Pending", email.ScheduledFor);
            }

            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }

    /// <summary>
    /// Calculates exponential backoff delay for retries.
    /// Retry 1: 1 minute, Retry 2: 5 minutes, Retry 3: 30 minutes
    /// </summary>
    private TimeSpan CalculateRetryDelay(int retryCount)
    {
        return retryCount switch
        {
            0 => TimeSpan.FromMinutes(1),
            1 => TimeSpan.FromMinutes(5),
            2 => TimeSpan.FromMinutes(30),
            _ => TimeSpan.FromHours(1)
        };
    }

    /// <summary>
    /// Updates Prometheus queue depth metrics by priority.
    /// </summary>
    private void UpdateQueueDepthMetrics(List<EmailQueue> pendingEmails)
    {
        var criticalCount = pendingEmails.Count(e => e.Priority >= 10);
        var highCount = pendingEmails.Count(e => e.Priority >= 5 && e.Priority < 10);
        var normalCount = pendingEmails.Count(e => e.Priority >= 0 && e.Priority < 5);
        var lowCount = pendingEmails.Count(e => e.Priority < 0);

        EmailQueueDepthGauge.WithLabels("critical").Set(criticalCount);
        EmailQueueDepthGauge.WithLabels("high").Set(highCount);
        EmailQueueDepthGauge.WithLabels("normal").Set(normalCount);
        EmailQueueDepthGauge.WithLabels("low").Set(lowCount);
    }
}
