namespace PromptVault.Contracts.JourneyTracking.Responses;

/// <summary>
/// Represents a conversion funnel definition
/// v1.5: User Journey Tracking - Phase 2 (Nov 8, 2025)
/// </summary>
public record FunnelDefinition
{
    /// <summary>
    /// Unique identifier for the funnel
    /// </summary>
    public string Id { get; init; } = string.Empty;

    /// <summary>
    /// Display name of the funnel
    /// </summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Description of what this funnel tracks
    /// </summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>
    /// Ordered list of steps in the funnel
    /// </summary>
    public List<FunnelStep> Steps { get; init; } = new();
}

/// <summary>
/// Represents a single step in a conversion funnel
/// </summary>
public record FunnelStep
{
    /// <summary>
    /// Step name
    /// </summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Event type(s) that satisfy this step
    /// </summary>
    public List<string> EventTypes { get; init; } = new();

    /// <summary>
    /// Optional page path pattern (supports wildcards)
    /// </summary>
    public string? PagePathPattern { get; init; }

    /// <summary>
    /// Optional action filter
    /// </summary>
    public string? Action { get; init; }
}

/// <summary>
/// Funnel analysis results
/// </summary>
public record FunnelAnalysisResponse
{
    /// <summary>
    /// Funnel definition
    /// </summary>
    public FunnelDefinition Funnel { get; init; } = new();

    /// <summary>
    /// Analysis results for each step
    /// </summary>
    public List<FunnelStepResult> StepResults { get; init; } = new();

    /// <summary>
    /// Date range analyzed
    /// </summary>
    public DateTime StartDate { get; init; }
    public DateTime EndDate { get; init; }

    /// <summary>
    /// Overall conversion rate (% who completed all steps)
    /// </summary>
    public decimal OverallConversionRate { get; init; }

    /// <summary>
    /// Total unique sessions/users at funnel start
    /// </summary>
    public int TotalStarted { get; init; }

    /// <summary>
    /// Total who completed all steps
    /// </summary>
    public int TotalCompleted { get; init; }
}

/// <summary>
/// Results for a single funnel step
/// </summary>
public record FunnelStepResult
{
    /// <summary>
    /// Step name
    /// </summary>
    public string StepName { get; init; } = string.Empty;

    /// <summary>
    /// Step index (0-based)
    /// </summary>
    public int StepIndex { get; init; }

    /// <summary>
    /// Number of unique sessions that reached this step
    /// </summary>
    public int Count { get; init; }

    /// <summary>
    /// Conversion rate from previous step (%)
    /// </summary>
    public decimal ConversionRate { get; init; }

    /// <summary>
    /// Drop-off rate from previous step (%)
    /// </summary>
    public decimal DropOffRate { get; init; }

    /// <summary>
    /// Percentage of original funnel entrants
    /// </summary>
    public decimal PercentOfTotal { get; init; }

    /// <summary>
    /// Average time to reach this step (in seconds)
    /// </summary>
    public double? AverageTimeToReach { get; init; }
}
