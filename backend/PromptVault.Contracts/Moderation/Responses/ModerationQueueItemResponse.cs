namespace PromptVault.Contracts.Moderation.Responses;

/// <summary>
/// Response model for a moderation queue item with content preview and aggregated flag data
/// </summary>
public class ModerationQueueItemResponse
{
    /// <summary>
    /// The moderation flag details
    /// </summary>
    public FlagResponse Flag { get; set; } = new();

    /// <summary>
    /// Preview text of the flagged content (truncated for display in queue)
    /// </summary>
    public string ContentPreview { get; set; } = string.Empty;

    /// <summary>
    /// Full content of the flagged item (for detailed review)
    /// </summary>
    public string ContentFull { get; set; } = string.Empty;

    /// <summary>
    /// Username of the content author
    /// </summary>
    public string ContentAuthor { get; set; } = string.Empty;

    /// <summary>
    /// Total number of flags against this content item
    /// </summary>
    public int AggregateFlagCount { get; set; }

    /// <summary>
    /// Whether the content is currently hidden
    /// </summary>
    public bool IsContentHidden { get; set; }

    /// <summary>
    /// Reason provided when content was hidden (if applicable)
    /// </summary>
    public string? ModerationReason { get; set; }
}
