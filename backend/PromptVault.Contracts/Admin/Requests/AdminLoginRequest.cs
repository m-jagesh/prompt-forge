using System.ComponentModel.DataAnnotations;

namespace PromptVault.Contracts.Admin.Requests;

/// <summary>
/// Request model for admin local login (CS-41237)
/// </summary>
public class AdminLoginRequest
{
    /// <summary>
    /// Admin user's email address
    /// </summary>
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Admin user's password
    /// </summary>
    [Required(ErrorMessage = "Password is required")]
    [MinLength(1, ErrorMessage = "Password is required")]
    public string Password { get; set; } = string.Empty;
}
