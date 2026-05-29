namespace PromptVault.Contracts.JourneyTracking.Responses;

/// <summary>
/// Represents a common user path through the application
/// v1.5: User Journey Tracking - Phase 3 (Nov 8, 2025)
/// </summary>
public record UserPath
{
    /// <summary>
    /// Sequence of page paths in order
    /// </summary>
    public List<string> Sequence { get; init; } = new();

    /// <summary>
    /// Number of sessions that followed this path
    /// </summary>
    public int Count { get; init; }

    /// <summary>
    /// Percentage of total sessions
    /// </summary>
    public decimal Percentage { get; init; }

    /// <summary>
    /// Average duration for this path (in seconds)
    /// </summary>
    public double AverageDuration { get; init; }
}

/// <summary>
/// Path analysis response
/// </summary>
public record PathAnalysisResponse
{
    /// <summary>
    /// Top common paths
    /// </summary>
    public List<UserPath> TopPaths { get; init; } = new();

    /// <summary>
    /// Total unique sessions analyzed
    /// </summary>
    public int TotalSessions { get; init; }

    /// <summary>
    /// Date range
    /// </summary>
    public DateTime StartDate { get; init; }
    public DateTime EndDate { get; init; }
}
