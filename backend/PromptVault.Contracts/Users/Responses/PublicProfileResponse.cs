namespace PromptVault.Contracts.Users.Responses;

/// <summary>
/// Public user profile response.
/// FEATURE_026: Public user profiles.
/// </summary>
public class PublicProfileResponse
{
    public string Username { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
    public string? Bio { get; set; }
    public string? AvatarUrl { get; set; }
    public int ReputationScore { get; set; }
    public bool IsPublic { get; set; }
    public DateTime JoinedAt { get; set; }
    public DateTime? LastActiveAt { get; set; }
    public UserStatsDto Stats { get; set; } = new();
    public List<BadgeSummaryDto> Badges { get; set; } = new();
    public List<PromptSummaryDto> RecentPrompts { get; set; } = new();
    public List<CommentSummaryDto> RecentComments { get; set; } = new();
    public bool? IsFollowing { get; set; }  // null if viewer not authenticated
    public bool CanFollow { get; set; }
}

/// <summary>
/// User statistics for profile display.
/// </summary>
public class UserStatsDto
{
    public int PromptsCreated { get; set; }
    public int CommentsPosted { get; set; }
    public int TotalUpvotes { get; set; }
    public int TotalDownvotes { get; set; }
    public int HelpfulReactions { get; set; }
    public int FollowerCount { get; set; }
    public int FollowingCount { get; set; }
}

/// <summary>
/// Badge summary for profile display.
/// </summary>
public class BadgeSummaryDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string IconName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Criteria { get; set; } = string.Empty;
    public int Points { get; set; }
    public DateTime AwardedAt { get; set; }
}

/// <summary>
/// Prompt summary for profile display.
/// </summary>
public class PromptSummaryDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int Upvotes { get; set; }
    public int Views { get; set; }
    public int CommentCount { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// Comment summary for profile display.
/// </summary>
public class CommentSummaryDto
{
    public Guid Id { get; set; }
    public Guid PromptId { get; set; }
    public string PromptTitle { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public int Upvotes { get; set; }
    public int Downvotes { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// User summary for follower/following lists.
/// </summary>
public class UserSummaryDto
{
    public string UserId { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
    public string? AvatarUrl { get; set; }
    public int ReputationScore { get; set; }
    public int FollowerCount { get; set; }
    public bool? IsFollowing { get; set; }  // null if viewer not authenticated
}

/// <summary>
/// Paginated list response for followers/following.
/// </summary>
public class UserListResponse
{
    public List<UserSummaryDto> Users { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public bool HasMore { get; set; }
}

/// <summary>
/// Response for follow status check.
/// FEATURE_026: User follow system.
/// </summary>
public class FollowStatusResponse
{
    /// <summary>
    /// Whether the current user is following the target user.
    /// </summary>
    public bool IsFollowing { get; set; }
}
