namespace PromptVault.Domain.Entities;

/// <summary>
/// User's email notification preferences per notification type.
/// </summary>
public class NotificationPreferences
{
    /// <summary>
    /// User ID - primary key and foreign key to AspNetUsers.
    /// </summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// Receive email when someone comments on your content.
    /// </summary>
    public bool CommentsEnabled { get; set; } = true;

    /// <summary>
    /// Comment notification frequency: Immediate, Daily, Weekly, Disabled.
    /// </summary>
    public string CommentsFrequency { get; set; } = "Immediate";

    /// <summary>
    /// Receive email for vote milestones.
    /// </summary>
    public bool VotesEnabled { get; set; } = false;

    /// <summary>
    /// Vote notification frequency: Immediate, Daily, Weekly, Disabled.
    /// </summary>
    public string VotesFrequency { get; set; } = "Daily";

    /// <summary>
    /// Receive moderation decision emails (always true - cannot disable critical notifications).
    /// </summary>
    public bool ModerationEnabled { get; set; } = true;

    /// <summary>
    /// Moderation notification frequency (always Immediate for critical notifications).
    /// </summary>
    public string ModerationFrequency { get; set; } = "Immediate";

    /// <summary>
    /// Receive weekly digest emails.
    /// </summary>
    public bool DigestsEnabled { get; set; } = false;

    /// <summary>
    /// Digest notification frequency: Daily, Weekly.
    /// </summary>
    public string DigestsFrequency { get; set; } = "Weekly";

    /// <summary>
    /// Receive system announcements (maintenance, features).
    /// </summary>
    public bool SystemEnabled { get; set; } = true;

    /// <summary>
    /// Global unsubscribe flag (excludes critical notifications like moderation).
    /// </summary>
    public bool UnsubscribedAll { get; set; } = false;

    /// <summary>
    /// Optimistic locking version number for concurrency control.
    /// </summary>
    public int Version { get; set; } = 0;

    /// <summary>
    /// Last preference update timestamp.
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
