using PromptVault.Domain.Repositories;
using PromptVault.Domain.ValueObjects;

namespace PromptVault.Domain.Aggregates.Moderation;

/// <summary>
/// Repository interface for UserSuspension aggregate
/// </summary>
public interface IUserSuspensionRepository : IRepository<UserSuspension, SuspensionId>
{
    /// <summary>
    /// Get active suspension for a user (if any)
    /// </summary>
    Task<UserSuspension?> GetActiveByUserIdAsync(string userId, CancellationToken ct = default);

    /// <summary>
    /// Get all suspensions for a user (history)
    /// </summary>
    Task<IReadOnlyList<UserSuspension>> GetByUserIdAsync(string userId, CancellationToken ct = default);

    /// <summary>
    /// Get all active suspensions
    /// </summary>
    Task<IReadOnlyList<UserSuspension>> GetActiveSuspensionsAsync(CancellationToken ct = default);

    /// <summary>
    /// Get expired suspensions that need to be processed
    /// </summary>
    Task<IReadOnlyList<UserSuspension>> GetExpiredSuspensionsAsync(CancellationToken ct = default);

    /// <summary>
    /// Check if user is currently suspended
    /// </summary>
    Task<bool> IsUserSuspendedAsync(string userId, CancellationToken ct = default);

    /// <summary>
    /// Get suspension count for a user
    /// </summary>
    Task<int> GetSuspensionCountAsync(string userId, CancellationToken ct = default);
}
