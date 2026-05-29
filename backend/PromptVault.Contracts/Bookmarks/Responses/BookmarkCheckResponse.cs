namespace PromptVault.Contracts.Bookmarks.Responses;

/// <summary>
/// Response DTO for checking if a prompt is bookmarked.
/// Optimized alternative to fetching all bookmarks.
/// </summary>
public sealed class BookmarkCheckResponse
{
    /// <summary>
    /// Whether the prompt is bookmarked by the current user.
    /// </summary>
    public bool IsBookmarked { get; set; }

    /// <summary>
    /// The bookmark ID if it exists, null otherwise.
    /// </summary>
    public Guid? BookmarkId { get; set; }
}
