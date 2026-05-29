using Microsoft.Extensions.Logging;
using PromptVault.Application.DTOs;
using PromptVault.Application.Interfaces;
using PromptVault.Application.Services;
using PromptVault.Domain.Events;

namespace PromptVault.Infrastructure.EventHandlers;

/// <summary>
/// Handles content moderation events (PromptHiddenEvent, CommentHiddenEvent) to notify content owners.
/// Moderation emails are always sent regardless of user preferences (cannot be disabled).
/// AUTH_MIGRATION Phase 3: Updated to use IUserService instead of UserManager
/// </summary>
public class ContentHiddenEventHandler
{
    private readonly EmailQueueService _emailQueueService;
    private readonly IEmailTemplateService _templateService;
    private readonly IUserService _userService;
    private readonly ILogger<ContentHiddenEventHandler> _logger;

    public ContentHiddenEventHandler(
        EmailQueueService emailQueueService,
        IEmailTemplateService templateService,
        IUserService userService,
        ILogger<ContentHiddenEventHandler> logger)
    {
        _emailQueueService = emailQueueService ?? throw new ArgumentNullException(nameof(emailQueueService));
        _templateService = templateService ?? throw new ArgumentNullException(nameof(templateService));
        _userService = userService ?? throw new ArgumentNullException(nameof(userService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Handles PromptHiddenEvent by queueing a moderation notification email.
    /// </summary>
    public async Task HandlePromptHiddenAsync(PromptHiddenEvent @event, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Handling PromptHiddenEvent for prompt {PromptId} by moderator {ModeratorId}",
            @event.PromptId,
            @event.ModeratedByUserId);

        await SendModerationEmailAsync(
            contentType: "prompt",
            contentTitle: @event.PromptTitle,
            ownerUserId: @event.OwnerUserId,
            reason: @event.Reason,
            moderatedAt: @event.ModeratedAt,
            contentId: @event.PromptId.Value.ToString(),
            cancellationToken);
    }

    /// <summary>
    /// Handles CommentHiddenEvent by queueing a moderation notification email.
    /// </summary>
    public async Task HandleCommentHiddenAsync(CommentHiddenEvent @event, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Handling CommentHiddenEvent for comment {CommentId} by moderator {ModeratorId}",
            @event.CommentId,
            @event.ModeratorUserId);

        // Truncate comment text for preview
        var commentPreview = TruncateText(@event.CommentText, 100);

        await SendModerationEmailAsync(
            contentType: "comment",
            contentTitle: commentPreview,
            ownerUserId: @event.AuthorUserId,
            reason: @event.Reason,
            moderatedAt: DateTime.UtcNow,
            contentId: @event.CommentId.Value.ToString(),
            cancellationToken);
    }

    private async Task SendModerationEmailAsync(
        string contentType,
        string contentTitle,
        string? ownerUserId,
        string reason,
        DateTime moderatedAt,
        string contentId,
        CancellationToken cancellationToken)
    {
        try
        {
            // Skip if content has no owner
            if (string.IsNullOrEmpty(ownerUserId))
            {
                _logger.LogDebug("Skipping moderation email - content has no owner");
                return;
            }

            // Fetch owner user details - AUTH_MIGRATION: Using IUserService
            var owner = await _userService.GetByIdAsync(ownerUserId);
            if (owner == null || string.IsNullOrEmpty(owner.Email))
            {
                _logger.LogWarning("Owner user {UserId} not found or has no email", ownerUserId);
                return;
            }

            // Prepare template model
            var model = new ContentModeratedModel
            {
                UserName = owner.DisplayName ?? owner.Email?.Split('@')[0] ?? "there",
                ContentType = contentType,
                ContentTitle = contentTitle,
                ModerationAction = "hidden",
                Reason = reason,
                AppealUrl = $"https://promptvault.com/appeal/{contentType}/{contentId}",
                ModeratedAt = moderatedAt
            };

            // Render email template
            var (htmlBody, textBody) = await _templateService.RenderEmailTemplateAsync(
                "ContentModerated",
                model,
                cancellationToken);

            // Queue email
            var message = new EmailMessage
            {
                To = owner.Email!, // Null check done above
                Subject = $"Your {contentType} has been moderated",
                BodyHtml = htmlBody,
                BodyText = textBody,
                TemplateName = "ContentModerated",
                IsHighPriority = true // Moderation emails are high priority
            };

            var queueId = await _emailQueueService.QueueEmailAsync(message, cancellationToken);

            if (queueId != null)
            {
                _logger.LogInformation(
                    "Moderation email queued for user {UserId} ({ContentType}) with queue ID {QueueId}",
                    ownerUserId,
                    contentType,
                    queueId);
            }
            else
            {
                _logger.LogWarning(
                    "Moderation email was not queued for user {UserId} (duplicate or rate limit)",
                    ownerUserId);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error sending moderation email for {ContentType} (Owner: {UserId})",
                contentType,
                ownerUserId);

            // Don't rethrow - email failure should not prevent moderation
        }
    }

    private static string TruncateText(string text, int maxLength)
    {
        if (string.IsNullOrEmpty(text) || text.Length <= maxLength)
            return text;

        return text.Substring(0, maxLength) + "...";
    }
}
