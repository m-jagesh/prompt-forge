using Microsoft.Extensions.Logging;
using PromptVault.Domain.Events;
using PromptVault.Domain.Repositories;

namespace PromptVault.Infrastructure.EventHandlers;

/// <summary>
/// Handles CommentUnhiddenEvent to increment prompt comment count when a comment is unhidden.
/// </summary>
public class CommentUnhiddenEventHandler
{
    private readonly IPromptRepository _promptRepository;
    private readonly ILogger<CommentUnhiddenEventHandler> _logger;

    public CommentUnhiddenEventHandler(
        IPromptRepository promptRepository,
        ILogger<CommentUnhiddenEventHandler> logger)
    {
        _promptRepository = promptRepository ?? throw new ArgumentNullException(nameof(promptRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Handles CommentUnhiddenEvent by incrementing the prompt's comment count.
    /// This ensures the visible comment count stays accurate when moderators unhide comments.
    /// </summary>
    public async Task HandleAsync(CommentUnhiddenEvent @event, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Handling CommentUnhiddenEvent for comment {CommentId} on prompt {PromptId} by moderator {ModeratorId}",
            @event.CommentId,
            @event.PromptId,
            @event.ModeratorUserId);

        try
        {
            var prompt = await _promptRepository.GetByIdAsync(@event.PromptId, cancellationToken);
            if (prompt != null)
            {
                prompt.IncrementCommentCount();
                _promptRepository.Update(prompt);
                // Note: Caller should SaveChanges after this handler completes

                _logger.LogDebug(
                    "Incremented comment count for prompt {PromptId} after unhiding comment, new count: {CommentCount}",
                    @event.PromptId,
                    prompt.CommentCount);
            }
            else
            {
                _logger.LogWarning("Prompt {PromptId} not found for comment count increment", @event.PromptId);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error handling CommentUnhiddenEvent for comment {CommentId}",
                @event.CommentId);
        }
    }
}
