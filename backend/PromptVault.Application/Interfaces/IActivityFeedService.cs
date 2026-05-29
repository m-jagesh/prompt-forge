using PromptVault.Domain.Aggregates;

namespace PromptVault.Application.Interfaces;

/// <summary>
/// Service for managing activity feed entries.
/// FEATURE_026: Activity feed for followed users.
/// </summary>
public interface IActivityFeedService
{
    /// <summary>
    /// Records a new activity event.
    /// </summary>
    Task RecordActivityAsync(
        string userId,
        ActivityType activityType,
        string? targetType = null,
        string? targetId = null,
        string? content = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the activity feed for a user (from users they follow).
    /// </summary>
    Task<ActivityFeedResult> GetUserFeedAsync(
        string userId,
        int page = 1,
        int pageSize = 20,
        ActivityType? filterByType = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a specific user's activity history.
    /// </summary>
    Task<ActivityFeedResult> GetUserActivityHistoryAsync(
        string userId,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Mark feed as read for a user (updates LastFeedReadAt timestamp).
    /// FEATURE_026: Activity feed mark-as-read functionality.
    /// </summary>
    Task MarkFeedAsReadAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get unread activity count for a user.
    /// FEATURE_026: Activity feed unread count badge.
    /// </summary>
    Task<int> GetUnreadCountAsync(string userId, CancellationToken cancellationToken = default);
}

/// <summary>
/// Result for activity feed queries.
/// </summary>
public class ActivityFeedResult
{
    public List<ActivityFeedItem> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public bool HasMore { get; set; }
}

/// <summary>
/// Activity feed item with user and target information.
/// </summary>
public class ActivityFeedItem
{
    public string Id { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
    public ActivityType ActivityType { get; set; }
    public string? TargetType { get; set; }
    public string? TargetId { get; set; }
    public string? Content { get; set; }
    public DateTime CreatedAt { get; set; }
}
