namespace PromptVault.Application.Interfaces;

using PromptVault.Contracts.Admin;

/// <summary>
/// Service for moderator analytics and statistics
/// </summary>
public interface IModeratorAnalyticsService
{
    /// <summary>
    /// Get aggregate statistics for moderator dashboard
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Dashboard statistics including total moderators, flags reviewed, response time, and top performer</returns>
    Task<ModeratorDashboardStatsResponse> GetModeratorStatsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Get list of all moderators with activity metrics
    /// </summary>
    /// <param name="searchTerm">Optional search filter by name or email</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of moderators with their activity counts from the last 30 days</returns>
    Task<ModeratorListResponse> GetAllModeratorsAsync(string? searchTerm = null, CancellationToken cancellationToken = default);
}
