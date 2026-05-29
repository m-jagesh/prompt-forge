namespace PromptVault.Contracts.Moderation.Responses;

/// <summary>
/// Response model for moderation queue with cursor pagination
/// </summary>
public class ModerationQueueResponse
{
    /// <summary>
    /// List of queue items in this page
    /// </summary>
    public List<ModerationQueueItemResponse> Items { get; set; } = new();

    /// <summary>
    /// Cursor for fetching the next page (null if no more pages)
    /// </summary>
    public string? NextCursor { get; set; }

    /// <summary>
    /// Whether there are more items available
    /// </summary>
    public bool HasMore { get; set; }

    /// <summary>
    /// Number of items in this response
    /// </summary>
    public int Count { get; set; }
}
