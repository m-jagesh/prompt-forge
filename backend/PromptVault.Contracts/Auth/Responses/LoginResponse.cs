namespace PromptVault.Contracts.Auth.Responses;

/// <summary>
/// Response model for successful login (FR-003)
/// </summary>
public class LoginResponse
{
    /// <summary>
    /// JWT access token (short-lived, ~15 minutes)
    /// </summary>
    public string AccessToken { get; set; } = string.Empty;

    /// <summary>
    /// Access token expiration timestamp (UTC)
    /// </summary>
    public DateTime ExpiresAt { get; set; }

    /// <summary>
    /// Token type (always "Bearer")
    /// </summary>
    public string TokenType { get; set; } = "Bearer";

    /// <summary>
    /// User information
    /// </summary>
    public UserInfo User { get; set; } = null!;
}

/// <summary>
/// User information included in login response
/// </summary>
public class UserInfo
{
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public bool EmailVerified { get; set; }
    public string[] Roles { get; set; } = Array.Empty<string>();
}
