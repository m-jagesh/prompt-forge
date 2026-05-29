namespace PromptVault.Application.DTOs;

/// <summary>
/// Query parameters for unified moderation feed
/// </summary>
public class UnifiedModerationFeedQuery
{
    /// <summary>
    /// Filter by item type: "flag", "hidden_content", "action", or "all"
    /// </summary>
    public string Type { get; set; } = "all";

    /// <summary>
    /// Filter by status: "pending", "resolved", "dismissed", "all"
    /// </summary>
    public string Status { get; set; } = "all";

    /// <summary>
    /// Filter by content type: "prompt", "comment", or "all"
    /// </summary>
    public string ContentType { get; set; } = "all";

    /// <summary>
    /// Start date for filtering (UTC)
    /// </summary>
    public DateTime? StartDate { get; set; }

    /// <summary>
    /// End date for filtering (UTC)
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// Page number (1-based)
    /// </summary>
    public int Page { get; set; } = 1;

    /// <summary>
    /// Items per page (max 200)
    /// </summary>
    public int PageSize { get; set; } = 50;

    /// <summary>
    /// Sort by: "date", "priority"
    /// </summary>
    public string SortBy { get; set; } = "date";
}

/// <summary>
/// Unified moderation feed response with paginated items
/// </summary>
public class UnifiedModerationFeedDto
{
    /// <summary>
    /// List of moderation feed items
    /// </summary>
    public List<ModerationFeedItemDto> Items { get; set; } = new();

    /// <summary>
    /// Pagination information
    /// </summary>
    public PaginationDto Pagination { get; set; } = new();

    /// <summary>
    /// Summary statistics for current filters
    /// </summary>
    public ModerationFeedSummaryDto Summary { get; set; } = new();
}

/// <summary>
/// Individual item in the moderation feed
/// </summary>
public class ModerationFeedItemDto
{
    /// <summary>
    /// Item type: "flag", "hidden_content", "action"
    /// </summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// Unique identifier for the item
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Content type: "prompt" or "comment"
    /// </summary>
    public string ContentType { get; set; } = string.Empty;

    /// <summary>
    /// Content ID (prompt or comment)
    /// </summary>
    public Guid? ContentId { get; set; }

    /// <summary>
    /// Content title or preview
    /// </summary>
    public string? ContentTitle { get; set; }

    /// <summary>
    /// Status: "pending", "resolved", "dismissed", "hidden", "visible"
    /// </summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// Reason for flag or moderation action
    /// </summary>
    public string? Reason { get; set; }

    /// <summary>
    /// User who submitted flag or was affected by action
    /// </summary>
    public string? SubmittedByUserId { get; set; }

    /// <summary>
    /// Moderator who took action
    /// </summary>
    public string? ModeratorId { get; set; }

    /// <summary>
    /// Timestamp when item was created
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Timestamp when item was last updated
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// Priority score (higher = more urgent)
    /// </summary>
    public int Priority { get; set; }

    /// <summary>
    /// Additional notes or context
    /// </summary>
    public string? Notes { get; set; }
}

/// <summary>
/// Summary statistics for moderation feed
/// </summary>
public class ModerationFeedSummaryDto
{
    /// <summary>
    /// Total pending flags
    /// </summary>
    public int PendingFlags { get; set; }

    /// <summary>
    /// Total hidden content items
    /// </summary>
    public int HiddenContent { get; set; }

    /// <summary>
    /// Actions taken today
    /// </summary>
    public int ActionsToday { get; set; }

    /// <summary>
    /// Average response time in hours
    /// </summary>
    public double AverageResponseTimeHours { get; set; }
}

/// <summary>
/// Command for bulk moderation operations
/// </summary>
public class BulkModerationCommand
{
    /// <summary>
    /// List of flag IDs to moderate
    /// </summary>
    public List<string> FlagIds { get; set; } = new();

    /// <summary>
    /// Action to take: "resolve", "dismiss", "hide_content"
    /// </summary>
    public string Action { get; set; } = string.Empty;

    /// <summary>
    /// Reason or notes for the action
    /// </summary>
    public string? Reason { get; set; }

    /// <summary>
    /// Whether to notify content owners
    /// </summary>
    public bool NotifyOwners { get; set; } = false;
}

/// <summary>
/// Result of bulk moderation operation
/// </summary>
public class BulkModerationResultDto
{
    /// <summary>
    /// Number of successfully processed items
    /// </summary>
    public int SuccessCount { get; set; }

    /// <summary>
    /// Number of failed items
    /// </summary>
    public int FailedCount { get; set; }

    /// <summary>
    /// List of successful flag IDs
    /// </summary>
    public List<string> SuccessfulIds { get; set; } = new();

    /// <summary>
    /// List of failed operations with reasons
    /// </summary>
    public List<BulkModerationErrorDto> Errors { get; set; } = new();

    /// <summary>
    /// Total time taken in milliseconds
    /// </summary>
    public long ProcessingTimeMs { get; set; }

    /// <summary>
    /// Moderator who performed the action
    /// </summary>
    public string ModeratorId { get; set; } = string.Empty;

    /// <summary>
    /// Timestamp when operation completed
    /// </summary>
    public DateTime CompletedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// Error details for failed bulk operation item
/// </summary>
public class BulkModerationErrorDto
{
    /// <summary>
    /// Flag ID that failed
    /// </summary>
    public string FlagId { get; set; } = string.Empty;

    /// <summary>
    /// Error message
    /// </summary>
    public string Error { get; set; } = string.Empty;
}
