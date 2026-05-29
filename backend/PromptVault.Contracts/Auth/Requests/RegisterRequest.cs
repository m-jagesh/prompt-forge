using System.ComponentModel.DataAnnotations;

namespace PromptVault.Contracts.Auth.Requests;

/// <summary>
/// Request model for user registration (FR-001)
/// </summary>
public class RegisterRequest
{
    /// <summary>
    /// User's email address - must be unique and valid format
    /// </summary>
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    [MaxLength(255, ErrorMessage = "Email cannot exceed 255 characters")]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Password - must meet complexity policy (min 8 chars, uppercase, lowercase, digit, symbol)
    /// </summary>
    [Required(ErrorMessage = "Password is required")]
    [MinLength(8, ErrorMessage = "Password must be at least 8 characters")]
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// Password confirmation - must match Password field
    /// </summary>
    [Required(ErrorMessage = "Password confirmation is required")]
    [Compare(nameof(Password), ErrorMessage = "Passwords do not match")]
    public string ConfirmPassword { get; set; } = string.Empty;

    /// <summary>
    /// Optional display name (defaults to email prefix if not provided)
    /// </summary>
    [MaxLength(100, ErrorMessage = "Display name cannot exceed 100 characters")]
    public string? DisplayName { get; set; }
}
