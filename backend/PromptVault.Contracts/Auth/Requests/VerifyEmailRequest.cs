using System.ComponentModel.DataAnnotations;

namespace PromptVault.Contracts.Auth.Requests;

/// <summary>
/// Request model for email verification (FR-002)
/// </summary>
public class VerifyEmailRequest
{
    /// <summary>
    /// User ID from verification link
    /// </summary>
    [Required(ErrorMessage = "User ID is required")]
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// Verification token from email link
    /// </summary>
    [Required(ErrorMessage = "Token is required")]
    public string Token { get; set; } = string.Empty;
}
