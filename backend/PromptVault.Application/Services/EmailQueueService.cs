using PromptVault.Application.DTOs;
using PromptVault.Domain.Entities;
using PromptVault.Domain.Repositories;

namespace PromptVault.Application.Services;

/// <summary>
/// Service for managing email queue operations with deduplication and rate limiting.
/// </summary>
public class EmailQueueService
{
    private readonly IEmailQueueRepository _queueRepository;
    private readonly IUnitOfWork _unitOfWork;

    // Rate limit: 50 emails per day per recipient
    private const int MaxEmailsPerDay = 50;
    
    // Deduplication window: 10 minutes
    private const int DeduplicationWindowMinutes = 10;

    public EmailQueueService(
        IEmailQueueRepository queueRepository,
        IUnitOfWork unitOfWork)
    {
        _queueRepository = queueRepository;
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// Queues an email for sending with deduplication and rate limiting.
    /// </summary>
    /// <param name="message">The email message to queue.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The queued email ID, or null if rejected due to deduplication or rate limiting.</returns>
    public async Task<string?> QueueEmailAsync(EmailMessage message, CancellationToken cancellationToken = default)
    {
        try
        {
            // Check for duplicate emails (same recipient + template within deduplication window)
            var isDuplicate = await _queueRepository.IsDuplicateAsync(
                message.To,
                message.TemplateName,
                DeduplicationWindowMinutes,
                cancellationToken
            );

            if (isDuplicate)
            {
                // Duplicate detected - skip
                return null;
            }

            // Check rate limit (emails sent today for this recipient)
            var todayCount = await _queueRepository.GetTodayCountForRecipientAsync(
                message.To,
                cancellationToken
            );

            if (todayCount >= MaxEmailsPerDay)
            {
                // Rate limit exceeded - skip
                return null;
            }

            // Create email queue entity
            var id = Guid.NewGuid().ToString();
            var emailQueue = new EmailQueue(id)
            {
                Id = id, // Explicitly set via property for EF Core tracking
                RecipientEmail = message.To,
                Subject = message.Subject,
                BodyHtml = message.BodyHtml ?? string.Empty,
                BodyText = message.BodyText,
                TemplateName = message.TemplateName,
                Priority = DeterminePriority(message),
                Status = EmailQueueStatus.Pending,
                CreatedAt = DateTime.UtcNow,
                RetryCount = 0
            };

            // Add to queue
            await _queueRepository.AddAsync(emailQueue, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return emailQueue.Id;
        }
        catch (Exception)
        {
            // Re-throw to let caller handle
            throw;
        }
    }

    /// <summary>
    /// Determines email priority based on template name and message flags.
    /// </summary>
    private int DeterminePriority(EmailMessage message)
    {
        // High priority (10): Security, moderation, password reset
        if (message.IsHighPriority || 
            message.TemplateName?.Contains("PasswordReset", StringComparison.OrdinalIgnoreCase) == true ||
            message.TemplateName?.Contains("Moderat", StringComparison.OrdinalIgnoreCase) == true ||
            message.TemplateName?.Contains("Security", StringComparison.OrdinalIgnoreCase) == true)
        {
            return 10;
        }

        // Low priority (-10): Digests, weekly summaries
        if (message.TemplateName?.Contains("Digest", StringComparison.OrdinalIgnoreCase) == true ||
            message.TemplateName?.Contains("Weekly", StringComparison.OrdinalIgnoreCase) == true)
        {
            return -10;
        }

        // Normal priority (0): Everything else
        return 0;
    }

    /// <summary>
    /// Gets the count of pending emails in the queue.
    /// </summary>
    public async Task<int> GetPendingCountAsync(CancellationToken cancellationToken = default)
    {
        return await _queueRepository.GetPendingCountAsync(cancellationToken);
    }

    /// <summary>
    /// Gets pending emails ready to be processed.
    /// </summary>
    public async Task<List<EmailQueue>> GetPendingEmailsAsync(
        int batchSize = 10,
        CancellationToken cancellationToken = default)
    {
        return await _queueRepository.GetPendingEmailsAsync(batchSize, cancellationToken);
    }
}
