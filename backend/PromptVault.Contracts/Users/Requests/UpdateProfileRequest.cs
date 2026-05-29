namespace PromptVault.Contracts.Users.Requests;

/// <summary>
/// Request model for updating user profile.
/// FEATURE_026: Public user profiles.
/// </summary>
public class UpdateProfileRequest
{
    /// <summary>
    /// Display name (3-100 characters, optional)
    /// </summary>
    public string? DisplayName { get; set; }

    /// <summary>
    /// User bio/description (0-500 characters, optional)
    /// </summary>
    public string? Bio { get; set; }

    /// <summary>
    /// Whether the profile should be public (default: true)
    /// </summary>
    public bool IsPublic { get; set; } = true;
}
