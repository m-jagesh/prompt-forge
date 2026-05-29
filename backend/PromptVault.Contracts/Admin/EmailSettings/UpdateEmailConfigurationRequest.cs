using System.ComponentModel.DataAnnotations;

namespace PromptVault.Contracts.Admin.EmailSettings;

/// <summary>
/// Request DTO for updating email configuration
/// Password is optional - only update if provided
/// </summary>
public record UpdateEmailConfigurationRequest
{
    [Required(ErrorMessage = "SMTP Host is required")]
    [StringLength(255, ErrorMessage = "SMTP Host cannot exceed 255 characters")]
    public string SmtpHost { get; init; } = string.Empty;

    [Required(ErrorMessage = "SMTP Port is required")]
    [Range(1, 65535, ErrorMessage = "SMTP Port must be between 1 and 65535")]
    public int SmtpPort { get; init; } = 587;

    [Required(ErrorMessage = "SMTP Username is required")]
    [StringLength(255, ErrorMessage = "SMTP Username cannot exceed 255 characters")]
    public string SmtpUsername { get; init; } = string.Empty;

    /// <summary>
    /// SMTP Password - Leave empty to keep existing password
    /// Only updated if value is provided
    /// </summary>
    [StringLength(500, ErrorMessage = "SMTP Password cannot exceed 500 characters")]
    public string? SmtpPassword { get; init; }

    [Required(ErrorMessage = "From Address is required")]
    [EmailAddress(ErrorMessage = "From Address must be a valid email address")]
    [StringLength(255, ErrorMessage = "From Address cannot exceed 255 characters")]
    public string FromAddress { get; init; } = string.Empty;

    [Required(ErrorMessage = "From Name is required")]
    [StringLength(255, ErrorMessage = "From Name cannot exceed 255 characters")]
    public string FromName { get; init; } = string.Empty;

    public bool EnableSsl { get; init; } = true;

    public bool EnableTls { get; init; } = true;
}
