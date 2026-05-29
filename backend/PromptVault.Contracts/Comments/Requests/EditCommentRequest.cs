using System.ComponentModel.DataAnnotations;

namespace PromptVault.Contracts.Comments.Requests;

/// <summary>
/// Request DTO for editing a comment
/// </summary>
public class EditCommentRequest
{
    /// <summary>
    /// Updated comment content (required, 1-5000 characters)
    /// </summary>
    [Required(ErrorMessage = "Comment text is required")]
    [StringLength(
        5000,
        MinimumLength = 1,
        ErrorMessage = "Comment text must be between 1 and 5000 characters"
    )]
    public string CommentText { get; set; } = string.Empty;
}
