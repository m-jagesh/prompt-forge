using Microsoft.Extensions.Logging;
using PromptVault.Application.DTOs;
using PromptVault.Application.Interfaces;
using PromptVault.Application.Services;
using PromptVault.Domain.Events;

namespace PromptVault.Infrastructure.EventHandlers;

/// <summary>
/// Handles UserRegisteredEvent to send welcome emails to new users.
/// </summary>
public class UserRegisteredEventHandler
{
    private readonly EmailQueueService _emailQueueService;
    private readonly IEmailTemplateService _templateService;
    private readonly ILogger<UserRegisteredEventHandler> _logger;

    public UserRegisteredEventHandler(
        EmailQueueService emailQueueService,
        IEmailTemplateService templateService,
        ILogger<UserRegisteredEventHandler> logger)
    {
        _emailQueueService = emailQueueService ?? throw new ArgumentNullException(nameof(emailQueueService));
        _templateService = templateService ?? throw new ArgumentNullException(nameof(templateService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Handles UserRegisteredEvent by queueing a welcome email.
    /// </summary>
    public async Task HandleAsync(UserRegisteredEvent @event, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Handling UserRegisteredEvent for user {UserId} ({Email})",
            @event.UserId,
            @event.Email);

        try
        {
            // Prepare template model
            var model = new WelcomeEmailModel
            {
                UserName = @event.DisplayName ?? "there",
                ExploreUrl = "https://promptvault.com/prompts",
                HelpUrl = "https://promptvault.com/help"
            };

            // Render email template
            var (htmlBody, textBody) = await _templateService.RenderEmailTemplateAsync(
                "Welcome",
                model,
                cancellationToken);

            // Queue email
            var message = new EmailMessage
            {
                To = @event.Email,
                Subject = "Welcome to PromptVault! 🎉",
                BodyHtml = htmlBody,
                BodyText = textBody,
                TemplateName = "Welcome",
                IsHighPriority = true // Welcome emails are high priority
            };

            var queueId = await _emailQueueService.QueueEmailAsync(message, cancellationToken);

            if (queueId != null)
            {
                _logger.LogInformation(
                    "Welcome email queued for user {UserId} with queue ID {QueueId}",
                    @event.UserId,
                    queueId);
            }
            else
            {
                _logger.LogWarning(
                    "Welcome email was not queued for user {UserId} (duplicate or rate limit)",
                    @event.UserId);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error handling UserRegisteredEvent for user {UserId}",
                @event.UserId);
            
            // Don't rethrow - email failure should not prevent registration
        }
    }
}
