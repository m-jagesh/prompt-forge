using PromptVault.Contracts.Users.Responses;

namespace PromptVault.Application.Interfaces;

/// <summary>
/// Service for leaderboard and reputation tier operations.
/// FEATURE_026: Reputation tiers and leaderboard.
/// </summary>
public interface ILeaderboardService
{
    /// <summary>
    /// Gets the leaderboard with optional filtering and pagination.
    /// </summary>
    Task<LeaderboardResponse> GetLeaderboardAsync(
        int page = 1,
        int pageSize = 50,
        string? tierFilter = null,
        string? currentUserId = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets reputation tier statistics.
    /// </summary>
    Task<ReputationTiersResponse> GetTierStatisticsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a user's current rank on the leaderboard.
    /// </summary>
    Task<int> GetUserRankAsync(string userId, CancellationToken cancellationToken = default);
}
