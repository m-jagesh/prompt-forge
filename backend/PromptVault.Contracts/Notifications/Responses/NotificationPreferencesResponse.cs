namespace PromptVault.Contracts.Notifications;

/// <summary>
/// Response DTO for user notification preferences.
/// </summary>
public record NotificationPreferencesResponse
{
    /// <summary>
    /// Gets or initializes the user ID.
    /// </summary>
    public required string UserId { get; init; }

    /// <summary>
    /// Gets or initializes whether comment notifications are enabled.
    /// </summary>
    public bool CommentsEnabled { get; init; }

    /// <summary>
    /// Gets or initializes the comment notification frequency (Immediate, Daily, Weekly, Disabled).
    /// </summary>
    public string CommentsFrequency { get; init; } = "Immediate";

    /// <summary>
    /// Gets or initializes whether vote milestone notifications are enabled.
    /// </summary>
    public bool VotesEnabled { get; init; }

    /// <summary>
    /// Gets or initializes the vote notification frequency (Immediate, Daily, Weekly, Disabled).
    /// </summary>
    public string VotesFrequency { get; init; } = "Daily";

    /// <summary>
    /// Gets or initializes whether moderation notifications are enabled (always true - critical).
    /// </summary>
    public bool ModerationEnabled { get; init; } = true;

    /// <summary>
    /// Gets or initializes the moderation notification frequency (always Immediate - critical).
    /// </summary>
    public string ModerationFrequency { get; init; } = "Immediate";

    /// <summary>
    /// Gets or initializes whether digest notifications are enabled.
    /// </summary>
    public bool DigestsEnabled { get; init; }

    /// <summary>
    /// Gets or initializes the digest frequency (Daily, Weekly).
    /// </summary>
    public string DigestsFrequency { get; init; } = "Weekly";

    /// <summary>
    /// Gets or initializes whether system announcement notifications are enabled.
    /// </summary>
    public bool SystemEnabled { get; init; } = true;

    /// <summary>
    /// Gets or initializes the global unsubscribe flag (excludes critical notifications).
    /// </summary>
    public bool UnsubscribedAll { get; init; }

    /// <summary>
    /// Gets or initializes the version number for optimistic concurrency control.
    /// </summary>
    public int Version { get; init; }

    /// <summary>
    /// Gets or initializes when the preferences were last updated.
    /// </summary>
    public DateTime UpdatedAt { get; init; }
}
