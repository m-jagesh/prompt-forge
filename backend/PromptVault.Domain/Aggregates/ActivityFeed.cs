using PromptVault.Domain.Common;
using PromptVault.Domain.ValueObjects;

namespace PromptVault.Domain.Aggregates;

/// <summary>
/// Represents an activity event in a user's feed.
/// FEATURE_026: Activity feed for followed users.
/// </summary>
public sealed class ActivityFeed : AggregateRoot<ActivityFeedId>
{
    private string _userId;
    private ActivityType _activityType;
    private string? _targetType;
    private string? _targetId;
    private string? _content; // JSON metadata
    private DateTime _createdAt;

    /// <summary>
    /// Gets the user ID who performed the activity.
    /// </summary>
    public string UserId => _userId;

    /// <summary>
    /// Gets the type of activity.
    /// </summary>
    public ActivityType ActivityType => _activityType;

    /// <summary>
    /// Gets the target entity type (e.g., "Prompt", "Comment", "Badge").
    /// </summary>
    public string? TargetType => _targetType;

    /// <summary>
    /// Gets the target entity ID.
    /// </summary>
    public string? TargetId => _targetId;

    /// <summary>
    /// Gets the JSON content/metadata for the activity.
    /// </summary>
    public string? Content => _content;

    /// <summary>
    /// Gets when the activity occurred.
    /// </summary>
    public new DateTime CreatedAt => _createdAt;

    // Private constructor for EF Core
    private ActivityFeed() : base(ActivityFeedId.NewId())
    {
        _userId = string.Empty;
    }

    private ActivityFeed(
        ActivityFeedId id,
        string userId,
        ActivityType activityType,
        string? targetType,
        string? targetId,
        string? content) : base(id)
    {
        _userId = userId;
        _activityType = activityType;
        _targetType = targetType;
        _targetId = targetId;
        _content = content;
        _createdAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Creates a new activity feed entry.
    /// </summary>
    public static ActivityFeed Create(
        string userId,
        ActivityType activityType,
        string? targetType = null,
        string? targetId = null,
        string? content = null)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentException("UserId cannot be empty", nameof(userId));

        return new ActivityFeed(
            ActivityFeedId.NewId(),
            userId,
            activityType,
            targetType,
            targetId,
            content);
    }
}

/// <summary>
/// Activity types for the feed.
/// </summary>
public enum ActivityType
{
    PromptCreated,
    CommentPosted,
    BadgeEarned,
    PromptUpvoted,
    CommentUpvoted,
    UserFollowed,
    PromptEdited,
    CommentEdited
}
