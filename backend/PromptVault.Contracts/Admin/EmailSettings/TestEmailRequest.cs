using System.ComponentModel.DataAnnotations;

namespace PromptVault.Contracts.Admin.EmailSettings;

/// <summary>
/// Request DTO for testing email configuration
/// </summary>
public record TestEmailRequest
{
    [Required(ErrorMessage = "Test email address is required")]
    [EmailAddress(ErrorMessage = "Must be a valid email address")]
    public string TestEmailAddress { get; init; } = string.Empty;
}
