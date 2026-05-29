namespace PromptVault.Contracts.Prompts.Responses;

/// <summary>
/// Paginated response for prompt list queries
/// </summary>
public class PromptListResponse
{
    /// <summary>
    /// List of prompt items
    /// </summary>
    public List<PromptListItemResponse> items { get; set; } = new();

    /// <summary>
    /// Total count of items matching the query
    /// </summary>
    public int totalCount { get; set; }

    /// <summary>
    /// Number of items skipped (offset)
    /// </summary>
    public int skip { get; set; }

    /// <summary>
    /// Number of items requested (limit)
    /// </summary>
    public int take { get; set; }

    /// <summary>
    /// Whether there are more items available after this page
    /// </summary>
    public bool hasMore => skip + items.Count < totalCount;
}
