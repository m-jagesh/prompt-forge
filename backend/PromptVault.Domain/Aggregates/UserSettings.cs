using PromptVault.Domain.Common;

namespace PromptVault.Domain.Aggregates;

/// <summary>
/// User settings aggregate for privacy, notification, and display preferences.
/// FEATURE_026: Public user profiles and user settings.
/// </summary>
public sealed class UserSettings : AggregateRoot<UserSettingsId>
{
    public string UserId { get; private set; } = string.Empty;

    // Privacy Settings
    public bool ShowEmail { get; private set; }
    public bool ShowActivity { get; private set; }
    public bool ShowStats { get; private set; }
    public bool AllowFollowers { get; private set; }

    // Notification Preferences
    public bool EmailOnCommentReply { get; private set; }
    public bool EmailOnMention { get; private set; }
    public bool EmailOnNewFollower { get; private set; }
    public bool EmailOnPromptUpdate { get; private set; }
    public bool InAppNotifications { get; private set; }

    // Display Preferences
    public string Theme { get; private set; } = "system";

    public new DateTime CreatedAt { get; private set; }
    public new DateTime UpdatedAt { get; private set; }

    // Private constructor for EF Core
    private UserSettings() { }

    private UserSettings(
        UserSettingsId id,
        string userId,
        bool showEmail,
        bool showActivity,
        bool showStats,
        bool allowFollowers,
        bool emailOnCommentReply,
        bool emailOnMention,
        bool emailOnNewFollower,
        bool emailOnPromptUpdate,
        bool inAppNotifications,
        string theme)
    {
        Id = id;
        UserId = userId;
        ShowEmail = showEmail;
        ShowActivity = showActivity;
        ShowStats = showStats;
        AllowFollowers = allowFollowers;
        EmailOnCommentReply = emailOnCommentReply;
        EmailOnMention = emailOnMention;
        EmailOnNewFollower = emailOnNewFollower;
        EmailOnPromptUpdate = emailOnPromptUpdate;
        InAppNotifications = inAppNotifications;
        Theme = theme;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Creates default settings for a new user.
    /// Default: Public profile, email notifications enabled, system theme.
    /// </summary>
    public static UserSettings CreateDefault(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentException("UserId cannot be empty", nameof(userId));

        return new UserSettings(
            id: new UserSettingsId(Guid.NewGuid()),
            userId: userId,
            showEmail: false,
            showActivity: true,
            showStats: true,
            allowFollowers: true,
            emailOnCommentReply: true,
            emailOnMention: true,
            emailOnNewFollower: true,
            emailOnPromptUpdate: false,
            inAppNotifications: true,
            theme: "system"
        );
    }

    /// <summary>
    /// Updates privacy settings.
    /// </summary>
    public void UpdatePrivacySettings(
        bool showEmail,
        bool showActivity,
        bool showStats,
        bool allowFollowers)
    {
        ShowEmail = showEmail;
        ShowActivity = showActivity;
        ShowStats = showStats;
        AllowFollowers = allowFollowers;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Updates notification preferences.
    /// </summary>
    public void UpdateNotificationPreferences(
        bool emailOnCommentReply,
        bool emailOnMention,
        bool emailOnNewFollower,
        bool emailOnPromptUpdate,
        bool inAppNotifications)
    {
        EmailOnCommentReply = emailOnCommentReply;
        EmailOnMention = emailOnMention;
        EmailOnNewFollower = emailOnNewFollower;
        EmailOnPromptUpdate = emailOnPromptUpdate;
        InAppNotifications = inAppNotifications;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Updates theme preference.
    /// Valid values: "system", "light", "dark"
    /// </summary>
    public void UpdateTheme(string theme)
    {
        if (string.IsNullOrWhiteSpace(theme))
            throw new ArgumentException("Theme cannot be empty", nameof(theme));

        if (theme != "system" && theme != "light" && theme != "dark")
            throw new ArgumentException("Invalid theme. Must be 'system', 'light', or 'dark'.", nameof(theme));

        Theme = theme;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Updates all settings at once.
    /// </summary>
    public void UpdateAll(
        bool showEmail,
        bool showActivity,
        bool showStats,
        bool allowFollowers,
        bool emailOnCommentReply,
        bool emailOnMention,
        bool emailOnNewFollower,
        bool emailOnPromptUpdate,
        bool inAppNotifications,
        string theme)
    {
        UpdatePrivacySettings(showEmail, showActivity, showStats, allowFollowers);
        UpdateNotificationPreferences(emailOnCommentReply, emailOnMention, emailOnNewFollower, emailOnPromptUpdate, inAppNotifications);
        UpdateTheme(theme);
    }
}

/// <summary>
/// Strongly-typed ID for UserSettings aggregate.
/// </summary>
public record UserSettingsId(Guid Value);
