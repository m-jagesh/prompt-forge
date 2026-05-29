using System.ComponentModel.DataAnnotations;

namespace PromptVault.Contracts.Notifications;

/// <summary>
/// Request DTO for updating user notification preferences.
/// </summary>
public record UpdateNotificationPreferencesRequest
{
    /// <summary>
    /// Gets or initializes whether comment notifications are enabled.
    /// </summary>
    public bool CommentsEnabled { get; init; }

    /// <summary>
    /// Gets or initializes the comment notification frequency.
    /// </summary>
    [Required]
    [RegularExpression("^(Immediate|Daily|Weekly|Disabled)$", 
        ErrorMessage = "CommentsFrequency must be one of: Immediate, Daily, Weekly, Disabled")]
    public string CommentsFrequency { get; init; } = "Immediate";

    /// <summary>
    /// Gets or initializes whether vote milestone notifications are enabled.
    /// </summary>
    public bool VotesEnabled { get; init; }

    /// <summary>
    /// Gets or initializes the vote notification frequency.
    /// </summary>
    [Required]
    [RegularExpression("^(Immediate|Daily|Weekly|Disabled)$",
        ErrorMessage = "VotesFrequency must be one of: Immediate, Daily, Weekly, Disabled")]
    public string VotesFrequency { get; init; } = "Daily";

    /// <summary>
    /// Gets or initializes whether digest notifications are enabled.
    /// </summary>
    public bool DigestsEnabled { get; init; }

    /// <summary>
    /// Gets or initializes the digest frequency.
    /// </summary>
    [Required]
    [RegularExpression("^(Daily|Weekly)$",
        ErrorMessage = "DigestsFrequency must be one of: Daily, Weekly")]
    public string DigestsFrequency { get; init; } = "Weekly";

    /// <summary>
    /// Gets or initializes whether system announcement notifications are enabled.
    /// </summary>
    public bool SystemEnabled { get; init; } = true;

    /// <summary>
    /// Gets or initializes the global unsubscribe flag.
    /// Note: Critical notifications (moderation) cannot be disabled.
    /// </summary>
    public bool UnsubscribedAll { get; init; }

    /// <summary>
    /// Gets or initializes the version number for optimistic concurrency control.
    /// Must match current version to prevent concurrent updates.
    /// </summary>
    [Required]
    [Range(0, int.MaxValue, ErrorMessage = "Version must be a non-negative integer")]
    public int Version { get; init; }
}
