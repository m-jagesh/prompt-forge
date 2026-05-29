using System.ComponentModel.DataAnnotations;

namespace PromptVault.Contracts.Bookmarks.Requests;

/// <summary>
/// Request DTO for adding a bookmark.
/// </summary>
public sealed class AddBookmarkRequest
{
    /// <summary>
    /// The ID of the prompt to bookmark.
    /// </summary>
    [Required(ErrorMessage = "Prompt ID is required.")]
    public Guid PromptId { get; set; }
}
