using System.ComponentModel.DataAnnotations;

namespace PromptVault.Contracts.Auth.Requests;

/// <summary>
/// Request model for resending verification email (FR-014)
/// </summary>
public class ResendVerificationRequest
{
    /// <summary>
    /// Email address of account needing verification
    /// </summary>
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    public string Email { get; set; } = string.Empty;
}
