using PromptVault.Contracts.Users.Responses;

namespace PromptVault.Contracts.Users.Requests;

/// <summary>
/// Request model for updating user settings.
/// All fields are optional - only provided fields will be updated.
/// FEATURE_026: Public user profiles - User settings management.
/// </summary>
public class UpdateUserSettingsRequest
{
    /// <summary>
    /// Privacy settings to update
    /// </summary>
    public PrivacySettingsDto? Privacy { get; set; }

    /// <summary>
    /// Notification preferences to update
    /// </summary>
    public NotificationPreferencesDto? Notifications { get; set; }

    /// <summary>
    /// Display settings to update
    /// </summary>
    public DisplaySettingsDto? Display { get; set; }
}
