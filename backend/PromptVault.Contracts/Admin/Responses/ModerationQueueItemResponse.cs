namespace PromptVault.Contracts.Admin.Responses;

/// <summary>
/// Item in the admin moderation queue (legacy)
/// </summary>
public class AdminPromptQueueItemResponse
{
    /// <summary>
    /// Prompt ID
    /// </summary>
    public Guid PromptId { get; set; }

    /// <summary>
    /// Prompt title
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Prompt content preview (truncated)
    /// </summary>
    public string ContentPreview { get; set; } = string.Empty;

    /// <summary>
    /// Current status (Visible, Hidden, Flagged)
    /// </summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// Number of user reports/flags (placeholder for future feature)
    /// </summary>
    public int FlagCount { get; set; }

    /// <summary>
    /// Prompt author/owner name
    /// </summary>
    public string? AuthorName { get; set; }

    /// <summary>
    /// Upvote count
    /// </summary>
    public int Upvotes { get; set; }

    /// <summary>
    /// Downvote count
    /// </summary>
    public int Downvotes { get; set; }

    /// <summary>
    /// View count
    /// </summary>
    public int ViewCount { get; set; }

    /// <summary>
    /// When the prompt was created
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// When the prompt was last updated
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// Reason for hiding (if hidden)
    /// </summary>
    public string? HideReason { get; set; }

    /// <summary>
    /// Who hid the prompt (if hidden)
    /// </summary>
    public string? HiddenBy { get; set; }

    /// <summary>
    /// When the prompt was hidden (if hidden)
    /// </summary>
    public DateTime? HiddenAt { get; set; }
}
