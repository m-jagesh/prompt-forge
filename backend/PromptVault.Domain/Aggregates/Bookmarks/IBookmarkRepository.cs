using PromptVault.Domain.Repositories;
using PromptVault.Domain.ValueObjects;

namespace PromptVault.Domain.Aggregates.Bookmarks;

/// <summary>
/// Repository interface for Bookmark aggregate
/// </summary>
public interface IBookmarkRepository : IRepository<Bookmark, BookmarkId>
{
    /// <summary>
    /// Get bookmark by user and prompt
    /// </summary>
    Task<Bookmark?> GetByUserAndPromptAsync(string userId, PromptId promptId, CancellationToken ct = default);

    /// <summary>
    /// Get all bookmarks for a user
    /// </summary>
    Task<IReadOnlyList<Bookmark>> GetByUserIdAsync(string userId, int skip = 0, int take = 50, CancellationToken ct = default);

    /// <summary>
    /// Get all bookmarks for a prompt
    /// </summary>
    Task<IReadOnlyList<Bookmark>> GetByPromptIdAsync(PromptId promptId, CancellationToken ct = default);

    /// <summary>
    /// Check if user has bookmarked a prompt
    /// </summary>
    Task<bool> ExistsAsync(string userId, PromptId promptId, CancellationToken ct = default);

    /// <summary>
    /// Get bookmark count for a user
    /// </summary>
    Task<int> GetCountByUserAsync(string userId, CancellationToken ct = default);

    /// <summary>
    /// Get bookmark count for a prompt
    /// </summary>
    Task<int> GetCountByPromptAsync(PromptId promptId, CancellationToken ct = default);
}
