using System.ComponentModel.DataAnnotations;

namespace PromptVault.Contracts.Moderation.Requests;

/// <summary>
/// Request model for hiding content (prompts or comments) due to moderation
/// </summary>
public class HideContentRequest
{
    /// <summary>
    /// Reason why the content is being hidden
    /// </summary>
    [Required(ErrorMessage = "Reason is required")]
    [MaxLength(500, ErrorMessage = "Reason cannot exceed 500 characters")]
    public string Reason { get; set; } = string.Empty;

    /// <summary>
    /// Optional flag ID if hiding content due to a specific flag
    /// </summary>
    public string? FlagId { get; set; }
}
