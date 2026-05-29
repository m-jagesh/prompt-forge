using System.ComponentModel.DataAnnotations;

namespace PromptVault.Contracts.Admin.Requests;

/// <summary>
/// Request to hide a prompt with a reason
/// </summary>
public class HidePromptRequest
{
    /// <summary>
    /// Reason for hiding the prompt (minimum 10 characters)
    /// </summary>
    [Required(ErrorMessage = "Reason is required")]
    [MinLength(10, ErrorMessage = "Reason must be at least 10 characters")]
    [MaxLength(500, ErrorMessage = "Reason cannot exceed 500 characters")]
    public string Reason { get; set; } = string.Empty;
}
