using System.ComponentModel.DataAnnotations;

namespace PromptVault.Contracts.Moderation.Requests;

/// <summary>
/// Request model for flagging inappropriate content (prompts or comments)
/// </summary>
public class FlagSubmissionRequest
{
    /// <summary>
    /// ID of the prompt or comment being flagged
    /// </summary>
    [Required(ErrorMessage = "TargetId is required")]
    public Guid TargetId { get; set; }

    /// <summary>
    /// Reason for flagging: Spam, OffensiveLanguage, CopyrightInfringement, MisleadingInformation, Other
    /// </summary>
    [Required(ErrorMessage = "Reason is required")]
    [RegularExpression("^(Spam|OffensiveLanguage|CopyrightInfringement|MisleadingInformation|Other)$", 
        ErrorMessage = "Invalid reason. Must be one of: Spam, OffensiveLanguage, CopyrightInfringement, MisleadingInformation, Other")]
    public string Reason { get; set; } = string.Empty;

    /// <summary>
    /// Optional additional context or details about the flag
    /// </summary>
    [MaxLength(2000, ErrorMessage = "Details cannot exceed 2000 characters")]
    public string? Details { get; set; }
}
