using Microsoft.Extensions.Logging;
using PromptVault.Application.DTOs;
using PromptVault.Application.Interfaces;
using PromptVault.Application.Services;
using PromptVault.Domain.Events;
using PromptVault.Domain.Repositories;

namespace PromptVault.Infrastructure.EventHandlers;

/// <summary>
/// Handles CommentCreatedEvent to notify prompt/comment owners of new replies.
/// AUTH_MIGRATION Phase 3: Updated to use IUserService instead of UserManager
/// </summary>
public class CommentCreatedEventHandler
{
    private readonly EmailQueueService _emailQueueService;
    private readonly IEmailTemplateService _templateService;
    private readonly IPromptRepository _promptRepository;
    private readonly ICommentRepository _commentRepository;
    private readonly IUserService _userService;
    private readonly INotificationPreferencesService _preferencesService;
    private readonly ILogger<CommentCreatedEventHandler> _logger;

    public CommentCreatedEventHandler(
        EmailQueueService emailQueueService,
        IEmailTemplateService templateService,
        IPromptRepository promptRepository,
        ICommentRepository commentRepository,
        IUserService userService,
        INotificationPreferencesService preferencesService,
        ILogger<CommentCreatedEventHandler> logger)
    {
        _emailQueueService = emailQueueService ?? throw new ArgumentNullException(nameof(emailQueueService));
        _templateService = templateService ?? throw new ArgumentNullException(nameof(templateService));
        _promptRepository = promptRepository ?? throw new ArgumentNullException(nameof(promptRepository));
        _commentRepository = commentRepository ?? throw new ArgumentNullException(nameof(commentRepository));
        _userService = userService ?? throw new ArgumentNullException(nameof(userService));
        _preferencesService = preferencesService ?? throw new ArgumentNullException(nameof(preferencesService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Handles CommentCreatedEvent by queueing a comment notification email.
    /// </summary>
    public async Task HandleAsync(CommentCreatedEvent @event, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Handling CommentCreatedEvent for comment {CommentId} on prompt {PromptId}",
            @event.CommentId,
            @event.PromptId);

        try
        {
            // FIRST: Fetch prompt (needed for both comment count and email)
            var prompt = await _promptRepository.GetByIdAsync(@event.PromptId, cancellationToken);
            if (prompt == null)
            {
                _logger.LogWarning("Prompt {PromptId} not found for CommentCreatedEvent", @event.PromptId);
                return;
            }

            // Update comment count
            prompt.IncrementCommentCount();
            _promptRepository.Update(prompt);
            // Note: Caller should SaveChanges after this handler completes

            // Skip email if commenter is anonymous (no user ID)
            if (string.IsNullOrEmpty(@event.AuthorUserId))
            {
                _logger.LogDebug("Skipping comment notification - commenter is anonymous");
                return;
            }

            // Determine recipient (prompt owner or parent comment author)
            string? recipientUserId = null;
            string? recipientEmail = null;
            string? recipientName = null;
            string contextType = "prompt";

            if (@event.ParentCommentId != null)
            {
                // This is a reply to a comment - notify parent comment author
                var parentComment = await _commentRepository.GetByIdAsync(@event.ParentCommentId, cancellationToken);
                if (parentComment?.AuthorUserId != null && parentComment.AuthorUserId != @event.AuthorUserId)
                {
                    recipientUserId = parentComment.AuthorUserId;
                    contextType = "comment";
                }
            }
            else
            {
                // This is a top-level comment - notify prompt owner
                if (!string.IsNullOrEmpty(@event.PromptOwnerUserId) && @event.PromptOwnerUserId != @event.AuthorUserId)
                {
                    recipientUserId = @event.PromptOwnerUserId;
                    contextType = "prompt";
                }
            }

            // Skip if no valid recipient or commenter = owner
            if (string.IsNullOrEmpty(recipientUserId))
            {
                _logger.LogDebug("Skipping comment notification - no valid recipient or commenter is owner");
                return;
            }

            // Fetch recipient user details - AUTH_MIGRATION: Using IUserService
            var recipientUser = await _userService.GetByIdAsync(recipientUserId);
            if (recipientUser == null || string.IsNullOrEmpty(recipientUser.Email))
            {
                _logger.LogWarning("Recipient user {UserId} not found or has no email", recipientUserId);
                return;
            }

            recipientEmail = recipientUser.Email;
            recipientName = recipientUser.DisplayName ?? recipientUser.Email?.Split('@')[0] ?? "there";

            // Fetch commenter details - AUTH_MIGRATION: Using IUserService
            string commenterName = "A user";
            if (!string.IsNullOrEmpty(@event.AuthorUserId))
            {
                var commenter = await _userService.GetByIdAsync(@event.AuthorUserId);
                if (commenter != null)
                {
                    commenterName = commenter.DisplayName ?? commenter.Email?.Split('@')[0] ?? "A user";
                }
            }

            // Check user notification preferences
            var shouldSend = await _preferencesService.ShouldSendEmailAsync(
                recipientUserId,
                "Comments",
                cancellationToken);

            if (!shouldSend)
            {
                _logger.LogDebug("Skipping comment notification - user {UserId} has disabled comment notifications", recipientUserId);
                return;
            }

            // Prepare template model (prompt already fetched above)
            var model = new CommentNotificationModel
            {
                RecipientName = recipientName,
                CommenterName = commenterName,
                PromptTitle = prompt.Title,
                CommentPreview = TruncateText(@event.CommentText, 150),
                CommentUrl = $"https://promptvault.com/prompts/{@event.PromptId}/comments/{@event.CommentId}",
                CommentedAt = DateTime.UtcNow
            };

            // Render email template
            var (htmlBody, textBody) = await _templateService.RenderEmailTemplateAsync(
                "CommentNotification",
                model,
                cancellationToken);

            // Queue email
            var message = new EmailMessage
            {
                To = recipientEmail,
                Subject = $"New comment on your {contextType}: {prompt.Title}",
                BodyHtml = htmlBody,
                BodyText = textBody,
                TemplateName = "CommentNotification",
                IsHighPriority = false // Comment notifications are normal priority
            };

            var queueId = await _emailQueueService.QueueEmailAsync(message, cancellationToken);

            if (queueId != null)
            {
                _logger.LogInformation(
                    "Comment notification email queued for user {UserId} with queue ID {QueueId}",
                    recipientUserId,
                    queueId);
            }
            else
            {
                _logger.LogWarning(
                    "Comment notification email was not queued for user {UserId} (duplicate or rate limit)",
                    recipientUserId);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error handling CommentCreatedEvent for comment {CommentId}",
                @event.CommentId);

            // Don't rethrow - email failure should not prevent comment creation
        }
    }

    private static string TruncateText(string text, int maxLength)
    {
        if (string.IsNullOrEmpty(text) || text.Length <= maxLength)
            return text;

        return text.Substring(0, maxLength) + "...";
    }
}
