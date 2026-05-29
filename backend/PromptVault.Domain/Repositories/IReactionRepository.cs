using PromptVault.Domain.Aggregates.Comments;
using PromptVault.Domain.ValueObjects;

namespace PromptVault.Domain.Repositories;

/// <summary>
/// Repository interface for managing comment reactions.
/// </summary>
public interface IReactionRepository
{
    /// <summary>
    /// Adds a reaction to a comment.
    /// </summary>
    /// <param name="reaction">The reaction to add</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task AddAsync(Reaction reaction, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes a reaction from a comment.
    /// </summary>
    /// <param name="reaction">The reaction to remove</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task RemoveAsync(Reaction reaction, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all reactions for a specific comment.
    /// </summary>
    /// <param name="commentId">The comment ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of reactions</returns>
    Task<IReadOnlyList<Reaction>> GetByCommentIdAsync(CommentId commentId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a user's reaction to a specific comment.
    /// </summary>
    /// <param name="commentId">The comment ID</param>
    /// <param name="userId">The reactor's user ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The reaction if found, null otherwise</returns>
    Task<Reaction?> GetUserReactionAsync(CommentId commentId, string userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets reaction counts grouped by type for a comment.
    /// </summary>
    /// <param name="commentId">The comment ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Dictionary of reaction type to count</returns>
    Task<Dictionary<ReactionType, int>> GetReactionCountsAsync(CommentId commentId, CancellationToken cancellationToken = default);
}
