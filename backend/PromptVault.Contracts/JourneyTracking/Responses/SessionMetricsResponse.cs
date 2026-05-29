namespace PromptVault.Contracts.JourneyTracking.Responses;

/// <summary>
/// Session metrics summary
/// </summary>
public record SessionMetricsResponse
{
    /// <summary>
    /// Total number of sessions
    /// </summary>
    public int TotalSessions { get; init; }

    /// <summary>
    /// Average session duration (seconds)
    /// </summary>
    public double AverageSessionDuration { get; init; }

    /// <summary>
    /// Median session duration (seconds)
    /// </summary>
    public double MedianSessionDuration { get; init; }

    /// <summary>
    /// Average pages per session
    /// </summary>
    public double AveragePageDepth { get; init; }

    /// <summary>
    /// Bounce rate (% of single-page sessions)
    /// </summary>
    public decimal BounceRate { get; init; }

    /// <summary>
    /// Sessions with only 1 page view
    /// </summary>
    public int BouncedSessions { get; init; }

    /// <summary>
    /// Distribution by session duration ranges
    /// </summary>
    public Dictionary<string, int> DurationDistribution { get; init; } = new();

    /// <summary>
    /// Distribution by page depth ranges
    /// </summary>
    public Dictionary<string, int> DepthDistribution { get; init; } = new();

    /// <summary>
    /// Date range
    /// </summary>
    public DateTime StartDate { get; init; }
    public DateTime EndDate { get; init; }
}
