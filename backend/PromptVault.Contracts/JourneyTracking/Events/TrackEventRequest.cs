namespace PromptVault.Contracts.JourneyTracking;

/// <summary>
/// Request to track a user journey event
/// v1.5: User Journey Tracking (Nov 8, 2025)
/// </summary>
public record TrackEventRequest
{
    /// <summary>
    /// Type of event (page_view, prompt_view, prompt_copy, etc.)
    /// </summary>
    public string EventType { get; init; } = string.Empty;

    /// <summary>
    /// Page path where the event occurred
    /// </summary>
    public string PagePath { get; init; } = string.Empty;

    /// <summary>
    /// Specific action taken (optional)
    /// </summary>
    public string? Action { get; init; }

    /// <summary>
    /// Additional metadata as JSON string (optional)
    /// </summary>
    public string? Metadata { get; init; }

    /// <summary>
    /// Duration of the event/page view in milliseconds (optional)
    /// </summary>
    public int? DurationMs { get; init; }

    /// <summary>
    /// Referrer URL
    /// </summary>
    public string? ReferrerUrl { get; init; }
}
