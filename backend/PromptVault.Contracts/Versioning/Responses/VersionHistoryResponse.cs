namespace PromptVault.Contracts.Versioning.Responses;

/// <summary>
/// Paginated response wrapper for version history lists.
/// Used by GET /api/prompts/{id}/versions endpoint.
/// </summary>
public class VersionHistoryResponse
{
    /// <summary>
    /// List of version summaries (ordered by CreatedAt DESC by default)
    /// </summary>
    public List<PromptVersionResponse> Versions { get; set; } = new();

    /// <summary>
    /// Total count of non-archived versions for this prompt
    /// </summary>
    public int TotalCount { get; set; }

    /// <summary>
    /// Cursor for fetching the next page (base64-encoded createdAt timestamp of last item)
    /// Null if no more pages available
    /// </summary>
    public string? NextCursor { get; set; }

    /// <summary>
    /// Whether there are more versions to fetch beyond this page
    /// </summary>
    public bool HasMore { get; set; }

    /// <summary>
    /// Number of items per page (defaults to 20)
    /// </summary>
    public int PageSize { get; set; } = 20;
}
