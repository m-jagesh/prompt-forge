namespace PromptVault.Contracts.Users.Responses;

/// <summary>
/// Response DTO for user settings.
/// FEATURE_026: Public user profiles - User settings management.
/// </summary>
public class UserSettingsResponse
{
    /// <summary>
    /// Privacy settings
    /// </summary>
    public PrivacySettingsDto Privacy { get; set; } = new();

    /// <summary>
    /// Notification preferences
    /// </summary>
    public NotificationPreferencesDto Notifications { get; set; } = new();

    /// <summary>
    /// Display settings
    /// </summary>
    public DisplaySettingsDto Display { get; set; } = new();
}

/// <summary>
/// Privacy settings section
/// </summary>
public class PrivacySettingsDto
{
    /// <summary>
    /// Whether to show email on public profile
    /// </summary>
    public bool ShowEmail { get; set; }

    /// <summary>
    /// Whether to show activity (recent prompts/comments) on public profile
    /// </summary>
    public bool ShowActivity { get; set; }

    /// <summary>
    /// Whether to show statistics (counts, reputation) on public profile
    /// </summary>
    public bool ShowStats { get; set; }

    /// <summary>
    /// Whether to allow other users to follow you
    /// </summary>
    public bool AllowFollowers { get; set; }
}

/// <summary>
/// Notification preferences section
/// </summary>
public class NotificationPreferencesDto
{
    /// <summary>
    /// Email notification when someone replies to your comment
    /// </summary>
    public bool EmailOnCommentReply { get; set; }

    /// <summary>
    /// Email notification when someone mentions you (@username)
    /// </summary>
    public bool EmailOnMention { get; set; }

    /// <summary>
    /// Email notification when someone follows you
    /// </summary>
    public bool EmailOnNewFollower { get; set; }

    /// <summary>
    /// Email notification when your prompt is updated/modified
    /// </summary>
    public bool EmailOnPromptUpdate { get; set; }

    /// <summary>
    /// In-app notifications (shown in notification center)
    /// </summary>
    public bool InAppNotifications { get; set; }
}

/// <summary>
/// Display settings section
/// </summary>
public class DisplaySettingsDto
{
    /// <summary>
    /// Theme preference: "system", "light", or "dark"
    /// </summary>
    public string Theme { get; set; } = "system";
}
