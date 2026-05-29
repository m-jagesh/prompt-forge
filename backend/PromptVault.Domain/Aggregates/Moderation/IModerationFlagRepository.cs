using PromptVault.Domain.Repositories;
using PromptVault.Domain.ValueObjects;

namespace PromptVault.Domain.Aggregates.Moderation;

/// <summary>
/// Repository interface for ModerationFlag aggregate
/// </summary>
public interface IModerationFlagRepository : IRepository<ModerationFlag, ModerationFlagId>
{
    /// <summary>
    /// Get all flags for a specific content item
    /// </summary>
    Task<IReadOnlyList<ModerationFlag>> GetByTargetAsync(FlagTargetType targetType, Guid targetId, CancellationToken ct = default);

    /// <summary>
    /// Get all pending flags (for moderation queue)
    /// </summary>
    Task<IReadOnlyList<ModerationFlag>> GetPendingFlagsAsync(int skip = 0, int take = 50, CancellationToken ct = default);

    /// <summary>
    /// Get flags by status
    /// </summary>
    Task<IReadOnlyList<ModerationFlag>> GetByStatusAsync(FlagStatus status, int skip = 0, int take = 50, CancellationToken ct = default);

    /// <summary>
    /// Get flags reported by a specific user
    /// </summary>
    Task<IReadOnlyList<ModerationFlag>> GetByReporterAsync(string userId, CancellationToken ct = default);

    /// <summary>
    /// Check if user has already flagged this content
    /// </summary>
    Task<bool> HasUserFlaggedAsync(FlagTargetType targetType, Guid targetId, string userId, CancellationToken ct = default);

    /// <summary>
    /// Get flag count for a content item
    /// </summary>
    Task<int> GetFlagCountAsync(FlagTargetType targetType, Guid targetId, CancellationToken ct = default);

    /// <summary>
    /// Get pending flag count (for moderator dashboard)
    /// </summary>
    Task<int> GetPendingCountAsync(CancellationToken ct = default);
}
