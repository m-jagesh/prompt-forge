namespace PromptVault.Contracts.Common.Responses;

/// <summary>
/// Pagination metadata for cursor-based navigation
/// </summary>
public class PaginationMetaResponse
{
    /// <summary>
    /// Cursor for the next page (ID of the last item in current page)
    /// </summary>
    public Guid? Cursor { get; set; }

    /// <summary>
    /// Number of items per page
    /// </summary>
    public int PageSize { get; set; }

    /// <summary>
    /// Whether there are more items available
    /// </summary>
    public bool HasMore { get; set; }

    /// <summary>
    /// Total count of items (optional, may be expensive to compute)
    /// </summary>
    public int? TotalCount { get; set; }
}
