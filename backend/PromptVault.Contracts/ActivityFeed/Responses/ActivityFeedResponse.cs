namespace PromptVault.Contracts.ActivityFeed.Responses;

/// <summary>
/// Activity feed item response
/// FEATURE_026: Activity feed for followed users
/// </summary>
public class ActivityFeedItemResponse
{
    /// <summary>
    /// Activity ID (unique identifier for this activity)
    /// </summary>
    public string ActivityId { get; set; } = string.Empty;

    /// <summary>
    /// Type of activity: prompt, comment, badge
    /// </summary>
    public string ActivityType { get; set; } = string.Empty;

    /// <summary>
    /// User who performed the activity
    /// </summary>
    public ActivityUserDto User { get; set; } = new();

    /// <summary>
    /// Activity description (e.g., "posted a prompt", "commented on")
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Target content (prompt title, comment text preview, badge name)
    /// </summary>
    public string ContentPreview { get; set; } = string.Empty;

    /// <summary>
    /// Link to the full content
    /// </summary>
    public string ContentUrl { get; set; } = string.Empty;

    /// <summary>
    /// Timestamp of the activity
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Additional metadata (prompt ID, comment ID, etc.)
    /// </summary>
    public Dictionary<string, string> Metadata { get; set; } = new();
}

/// <summary>
/// User information in activity feed
/// </summary>
public class ActivityUserDto
{
    public string UserId { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
    public string? AvatarUrl { get; set; }
}

/// <summary>
/// Paginated activity feed response
/// </summary>
public class ActivityFeedResponse
{
    public List<ActivityFeedItemResponse> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public bool HasMore { get; set; }
}
