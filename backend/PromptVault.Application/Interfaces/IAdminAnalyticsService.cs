using PromptVault.Application.DTOs;

namespace PromptVault.Application.Interfaces;

/// <summary>
/// Interface for admin analytics and dashboard statistics service.
/// Provides aggregated metrics for admin dashboard, platform analytics, and user activity.
/// Implementation is in Infrastructure layer to avoid Application layer dependencies on EF Core and ASP.NET Identity.
/// </summary>
public interface IAdminAnalyticsService
{
    /// <summary>
    /// Get complete dashboard statistics for admin overview.
    /// Aggregates user, content, moderation, and activity metrics.
    /// </summary>
    Task<DashboardStatsDto> GetDashboardStatsAsync(CancellationToken ct = default);

    /// <summary>
    /// Get platform analytics with growth trends and engagement metrics.
    /// Supports date range filtering and different granularities (day/week/month).
    /// </summary>
    Task<PlatformAnalyticsDto> GetPlatformAnalyticsAsync(
        DateTime startDate,
        DateTime endDate,
        string granularity = "day",
        CancellationToken ct = default);

    /// <summary>
    /// Get user activity analytics showing top contributors and retention metrics.
    /// </summary>
    Task<UserActivityAnalyticsDto> GetUserActivityAnalyticsAsync(
        string period = "30d",
        string sortBy = "activity",
        int limit = 50,
        CancellationToken ct = default);
}
