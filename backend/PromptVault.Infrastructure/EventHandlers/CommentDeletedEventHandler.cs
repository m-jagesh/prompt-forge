using Microsoft.Extensions.Logging;
using PromptVault.Domain.Events;
using PromptVault.Domain.Repositories;

namespace PromptVault.Infrastructure.EventHandlers;

/// <summary>
/// Handles CommentDeletedEvent to decrement prompt comment count.
/// Only decrements if the comment was visible (not hidden and not already deleted).
/// </summary>
public class CommentDeletedEventHandler
{
    private readonly IPromptRepository _promptRepository;
    private readonly ICommentRepository _commentRepository;
    private readonly ILogger<CommentDeletedEventHandler> _logger;

    public CommentDeletedEventHandler(
        IPromptRepository promptRepository,
        ICommentRepository commentRepository,
        ILogger<CommentDeletedEventHandler> logger)
    {
        _promptRepository = promptRepository ?? throw new ArgumentNullException(nameof(promptRepository));
        _commentRepository = commentRepository ?? throw new ArgumentNullException(nameof(commentRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Handles CommentDeletedEvent by decrementing the prompt's comment count.
    /// Only decrements if the comment was visible before deletion.
    /// </summary>
    public async Task HandleAsync(CommentDeletedEvent @event, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Handling CommentDeletedEvent for comment {CommentId} on prompt {PromptId}",
            @event.CommentId,
            @event.PromptId);

        try
        {
            // Fetch the comment to check if it was visible before deletion
            var comment = await _commentRepository.GetByIdAsync(@event.CommentId, cancellationToken);
            if (comment == null)
            {
                _logger.LogWarning("Comment {CommentId} not found for CommentDeletedEvent", @event.CommentId);
                return;
            }

            // Only decrement count if the comment was visible (not hidden)
            // The comment is already marked as deleted at this point, so we only check IsHidden
            if (!comment.IsHidden)
            {
                var prompt = await _promptRepository.GetByIdAsync(@event.PromptId, cancellationToken);
                if (prompt != null)
                {
                    prompt.DecrementCommentCount();
                    _promptRepository.Update(prompt);
                    // Note: Caller should SaveChanges after this handler completes

                    _logger.LogDebug(
                        "Decremented comment count for prompt {PromptId}, new count: {CommentCount}",
                        @event.PromptId,
                        prompt.CommentCount);
                }
                else
                {
                    _logger.LogWarning("Prompt {PromptId} not found for comment count decrement", @event.PromptId);
                }
            }
            else
            {
                _logger.LogDebug(
                    "Skipped comment count decrement for hidden comment {CommentId}",
                    @event.CommentId);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error handling CommentDeletedEvent for comment {CommentId}",
                @event.CommentId);
        }
    }
}
