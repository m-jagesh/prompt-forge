using System.ComponentModel.DataAnnotations;

namespace PromptVault.Contracts.Comments.Requests;

/// <summary>
/// Request DTO for creating a comment
/// </summary>
public class CreateCommentRequest
{
    /// <summary>
    /// Commenter's display name (optional for authenticated users, required for anonymous, max 100 characters)
    /// </summary>
    [StringLength(
        100,
        MinimumLength = 1,
        ErrorMessage = "Author name must be between 1 and 100 characters"
    )]
    public string? AuthorName { get; set; }

    /// <summary>
    /// Commenter's email address (optional for authenticated users, required for anonymous, max 255 characters)
    /// </summary>
    [EmailAddress(ErrorMessage = "Invalid email format")]
    [StringLength(255, ErrorMessage = "Email must not exceed 255 characters")]
    public string? AuthorEmail { get; set; }

    /// <summary>
    /// Comment content (required, 1-2000 characters)
    /// </summary>
    [Required(ErrorMessage = "Comment text is required")]
    [StringLength(
        2000,
        MinimumLength = 1,
        ErrorMessage = "Comment text must be between 1 and 2000 characters"
    )]
    public string CommentText { get; set; } = string.Empty;
}
