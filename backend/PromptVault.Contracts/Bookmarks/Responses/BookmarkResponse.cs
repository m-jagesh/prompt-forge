namespace PromptVault.Contracts.Bookmarks.Responses;

/// <summary>
/// Response DTO for bookmark operations.
/// </summary>
public sealed class BookmarkResponse
{
    /// <summary>
    /// The bookmark ID.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// The ID of the bookmarked prompt.
    /// </summary>
    public Guid PromptId { get; set; }

    /// <summary>
    /// The ID of the user who created the bookmark.
    /// </summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// When the bookmark was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Optional: Prompt title (for list display).
    /// </summary>
    public string? PromptTitle { get; set; }

    /// <summary>
    /// Optional: Prompt description (for list display).
    /// </summary>
    public string? PromptDescription { get; set; }
}
