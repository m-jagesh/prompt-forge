namespace PromptVault.Contracts.Admin.Responses;

/// <summary>
/// Response DTO for user information with assigned roles.
/// </summary>
public class UserRoleResponse
{
    /// <summary>
    /// The unique identifier of the user.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// The user's email address.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// The user's username.
    /// </summary>
    public string UserName { get; set; } = string.Empty;

    /// <summary>
    /// List of roles assigned to the user.
    /// </summary>
    public IList<string> Roles { get; set; } = new List<string>();

    /// <summary>
    /// Indicates whether the user's email is confirmed.
    /// </summary>
    public bool EmailConfirmed { get; set; }

    /// <summary>
    /// The timestamp when the user's email was verified (UTC).
    /// </summary>
    public DateTime? EmailVerifiedAt { get; set; }

    /// <summary>
    /// The timestamp of the user's last login (UTC).
    /// </summary>
    public DateTime? LastLoginAt { get; set; }
}
