namespace PromptVault.Domain.Aggregates;

/// <summary>
/// Represents a single event in a user's journey through the platform
/// v1.5: User Journey Tracking (Nov 8, 2025)
/// </summary>
public class UserJourneyEvent
{
    /// <summary>
    /// Unique identifier for the event
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Session identifier (GUID) - tracks events across a single session
    /// </summary>
    public string SessionId { get; set; } = string.Empty;

    /// <summary>
    /// User ID (nullable) - null for anonymous users
    /// </summary>
    public string? UserId { get; set; }

    /// <summary>
    /// Type of event (page_view, prompt_view, prompt_copy, etc.)
    /// </summary>
    public string EventType { get; set; } = string.Empty;

    /// <summary>
    /// Page path where the event occurred (e.g., "/prompts/123")
    /// </summary>
    public string PagePath { get; set; } = string.Empty;

    /// <summary>
    /// Specific action taken (optional, e.g., "copy", "vote_up")
    /// </summary>
    public string? Action { get; set; }

    /// <summary>
    /// Additional metadata as JSON (optional)
    /// </summary>
    public string? Metadata { get; set; }

    /// <summary>
    /// Duration of the event/page view in milliseconds (optional)
    /// </summary>
    public int? DurationMs { get; set; }

    /// <summary>
    /// Referrer URL (where the user came from)
    /// </summary>
    public string? ReferrerUrl { get; set; }

    /// <summary>
    /// Timestamp when the event occurred
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
