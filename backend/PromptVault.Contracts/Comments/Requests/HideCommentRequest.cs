using System.ComponentModel.DataAnnotations;

namespace PromptVault.Contracts.Comments.Requests;

/// <summary>
/// Request DTO for hiding a comment (moderator action)
/// </summary>
public class HideCommentRequest
{
    /// <summary>
    /// Reason for hiding the comment (required, max 500 characters)
    /// </summary>
    [Required(ErrorMessage = "Reason is required")]
    [StringLength(
        500,
        MinimumLength = 1,
        ErrorMessage = "Reason must be between 1 and 500 characters"
    )]
    public string Reason { get; set; } = string.Empty;
}
