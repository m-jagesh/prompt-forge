using System.ComponentModel.DataAnnotations;

namespace PromptVault.Contracts.Auth.Requests;

/// <summary>
/// Request model for user login (FR-003)
/// </summary>
public class LoginRequest
{
    /// <summary>
    /// User's email address
    /// </summary>
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// User's password
    /// </summary>
    [Required(ErrorMessage = "Password is required")]
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// Optional: Remember me for extended refresh token lifetime
    /// </summary>
    public bool RememberMe { get; set; } = false;
}
