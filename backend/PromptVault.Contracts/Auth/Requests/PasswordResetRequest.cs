using System.ComponentModel.DataAnnotations;

namespace PromptVault.Contracts.Auth.Requests;

/// <summary>
/// Request to initiate password reset flow.
/// </summary>
public class RequestPasswordResetRequest
{
    /// <summary>
    /// Email address of the account requesting password reset.
    /// </summary>
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email address format")]
    public string Email { get; set; } = null!;
}

/// <summary>
/// Request to confirm password reset with new password.
/// </summary>
public class ConfirmPasswordResetRequest
{
    /// <summary>
    /// Reset token received via email.
    /// </summary>
    [Required(ErrorMessage = "Token is required")]
    public string Token { get; set; } = null!;

    /// <summary>
    /// New password compliant with password policy.
    /// </summary>
    [Required(ErrorMessage = "Password is required")]
    [MinLength(8, ErrorMessage = "Password must be at least 8 characters")]
    public string NewPassword { get; set; } = null!;
}
