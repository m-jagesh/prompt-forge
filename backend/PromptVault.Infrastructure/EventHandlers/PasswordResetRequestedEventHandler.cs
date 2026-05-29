using Microsoft.Extensions.Logging;
using PromptVault.Application.DTOs;
using PromptVault.Application.Interfaces;
using PromptVault.Application.Services;
using PromptVault.Domain.Events;

namespace PromptVault.Infrastructure.EventHandlers;

/// <summary>
/// Handles PasswordResetRequestedEvent to send password reset emails with secure tokens.
/// Password reset emails are always sent regardless of preferences (security critical).
/// AUTH_MIGRATION Phase 3: Note - Password reset is handled by Auth0 for Auth0 users.
/// This handler remains for legacy compatibility but may not be triggered for Auth0 users.
/// </summary>
public class PasswordResetRequestedEventHandler
{
    private readonly EmailQueueService _emailQueueService;
    private readonly IEmailTemplateService _templateService;
    private readonly IUserService _userService;
    private readonly ILogger<PasswordResetRequestedEventHandler> _logger;

    public PasswordResetRequestedEventHandler(
        EmailQueueService emailQueueService,
        IEmailTemplateService templateService,
        IUserService userService,
        ILogger<PasswordResetRequestedEventHandler> logger)
    {
        _emailQueueService = emailQueueService ?? throw new ArgumentNullException(nameof(emailQueueService));
        _templateService = templateService ?? throw new ArgumentNullException(nameof(templateService));
        _userService = userService ?? throw new ArgumentNullException(nameof(userService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Handles PasswordResetRequestedEvent by queueing a password reset email with secure token.
    /// </summary>
    public async Task HandleAsync(PasswordResetRequestedEvent @event, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Handling PasswordResetRequestedEvent for user {UserId} ({Email})",
            @event.UserId,
            @event.Email);

        try
        {
            // Calculate expiry hours from now
            var expiryHours = (int)(@event.ExpiresAt - @event.RequestedAt).TotalHours;
            if (expiryHours < 1) expiryHours = 24; // Default to 24 hours

            // Prepare template model
            var model = new PasswordResetModel
            {
                UserName = "there", // TODO: Fetch user display name from UserManager
                ResetUrl = $"https://promptvault.com/reset-password?token={Uri.EscapeDataString(@event.ResetToken)}",
                ExpiryHours = expiryHours,
                RequestedAt = @event.RequestedAt
            };

            // Render email template
            var (htmlBody, textBody) = await _templateService.RenderEmailTemplateAsync(
                "PasswordReset",
                model,
                cancellationToken);

            // Queue email
            var message = new EmailMessage
            {
                To = @event.Email,
                Subject = "Reset your PromptVault password",
                BodyHtml = htmlBody,
                BodyText = textBody,
                TemplateName = "PasswordReset",
                IsHighPriority = true // Password reset emails are high priority (security)
            };

            var queueId = await _emailQueueService.QueueEmailAsync(message, cancellationToken);

            if (queueId != null)
            {
                _logger.LogInformation(
                    "Password reset email queued for user {UserId} with queue ID {QueueId}",
                    @event.UserId,
                    queueId);
            }
            else
            {
                _logger.LogWarning(
                    "Password reset email was not queued for user {UserId} (duplicate or rate limit)",
                    @event.UserId);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error handling PasswordResetRequestedEvent for user {UserId}",
                @event.UserId);

            // Don't rethrow - email failure should not prevent password reset request
            // However, the calling code should check if the email was queued successfully
        }
    }
}
