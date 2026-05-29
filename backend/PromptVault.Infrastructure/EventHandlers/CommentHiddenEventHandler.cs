using Microsoft.Extensions.Logging;
using PromptVault.Domain.Events;
using PromptVault.Domain.Repositories;

namespace PromptVault.Infrastructure.EventHandlers;

/// <summary>
/// Handles CommentHiddenEvent to decrement prompt comment count when a comment is hidden.
/// </summary>
public class CommentHiddenEventHandler
{
    private readonly IPromptRepository _promptRepository;
    private readonly ILogger<CommentHiddenEventHandler> _logger;

    public CommentHiddenEventHandler(
        IPromptRepository promptRepository,
        ILogger<CommentHiddenEventHandler> logger)
    {
        _promptRepository = promptRepository ?? throw new ArgumentNullException(nameof(promptRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Handles CommentHiddenEvent by decrementing the prompt's comment count.
    /// This ensures the visible comment count stays accurate when moderators hide comments.
    /// </summary>
    public async Task HandleAsync(CommentHiddenEvent @event, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Handling CommentHiddenEvent for comment {CommentId} on prompt {PromptId} by moderator {ModeratorId}",
            @event.CommentId,
            @event.PromptId,
            @event.ModeratorUserId);

        try
        {
            var prompt = await _promptRepository.GetByIdAsync(@event.PromptId, cancellationToken);
            if (prompt != null)
            {
                prompt.DecrementCommentCount();
                _promptRepository.Update(prompt);
                // Note: Caller should SaveChanges after this handler completes

                _logger.LogDebug(
                    "Decremented comment count for prompt {PromptId} after hiding comment, new count: {CommentCount}",
                    @event.PromptId,
                    prompt.CommentCount);
            }
            else
            {
                _logger.LogWarning("Prompt {PromptId} not found for comment count decrement", @event.PromptId);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error handling CommentHiddenEvent for comment {CommentId}",
                @event.CommentId);
        }
    }
}
