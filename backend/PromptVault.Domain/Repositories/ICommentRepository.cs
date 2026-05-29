using PromptVault.Domain.Aggregates.Comments;
using PromptVault.Domain.ValueObjects;

namespace PromptVault.Domain.Repositories;

/// <summary>
/// Repository interface for Comment aggregates.
/// </summary>
public interface ICommentRepository : IRepository<Comment, CommentId>
{
    /// <summary>
    /// Gets all comments for a specific prompt.
    /// </summary>
    Task<IReadOnlyList<Comment>> GetByPromptIdAsync(
        PromptId promptId,
        bool includeHidden = false,
        bool includeDeleted = false,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets comment count for a prompt.
    /// </summary>
    Task<int> GetCommentCountAsync(
        PromptId promptId,
        bool includeHidden = false,
        bool includeDeleted = false,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets comment counts for multiple prompts (batch operation to avoid N+1 queries).
    /// </summary>
    Task<Dictionary<PromptId, int>> GetCommentCountsByPromptIdsAsync(
        IEnumerable<PromptId> promptIds,
        bool includeHidden = false,
        bool includeDeleted = false,
        CancellationToken cancellationToken = default);
}
