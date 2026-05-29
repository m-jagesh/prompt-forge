namespace PromptVault.Contracts.JourneyTracking;

/// <summary>
/// Response containing a journey event
/// v1.5: User Journey Tracking (Nov 8, 2025)
/// </summary>
public record JourneyEventResponse
{
    /// <summary>
    /// Unique identifier for the event
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// Session identifier
    /// </summary>
    public string SessionId { get; init; } = string.Empty;

    /// <summary>
    /// User ID (null for anonymous)
    /// </summary>
    public string? UserId { get; init; }

    /// <summary>
    /// Type of event
    /// </summary>
    public string EventType { get; init; } = string.Empty;

    /// <summary>
    /// Page path
    /// </summary>
    public string PagePath { get; init; } = string.Empty;

    /// <summary>
    /// Action taken
    /// </summary>
    public string? Action { get; init; }

    /// <summary>
    /// Metadata as JSON
    /// </summary>
    public string? Metadata { get; init; }

    /// <summary>
    /// Duration in milliseconds
    /// </summary>
    public int? DurationMs { get; init; }

    /// <summary>
    /// Referrer URL
    /// </summary>
    public string? ReferrerUrl { get; init; }

    /// <summary>
    /// Timestamp when the event occurred
    /// </summary>
    public DateTime Timestamp { get; init; }
}
