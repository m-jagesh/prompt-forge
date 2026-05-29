namespace PromptVault.Application.DTOs;

// ============================================================================
// User Search & List DTOs
// ============================================================================

/// <summary>
/// Query parameters for searching/filtering users
/// </summary>
public class UserSearchQuery
{
    public string? Search { get; set; } // Username/email search
    public string? Role { get; set; } // Admin|Moderator|User
    public string? Status { get; set; } // active|suspended|all
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 50;
    public string SortBy { get; set; } = "created"; // created|activity|username
    public string SortOrder { get; set; } = "desc"; // asc|desc
}

/// <summary>
/// Paginated list of users
/// </summary>
public class PaginatedUsersDto
{
    public List<UserSummaryDto> Users { get; set; } = new();
    public PaginationDto Pagination { get; set; } = new();
}

/// <summary>
/// User summary for list views
/// </summary>
public class UserSummaryDto
{
    public string Id { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public List<string> Roles { get; set; } = new();
    public bool EmailConfirmed { get; set; }
    public DateTime? EmailVerifiedAt { get; set; }
    public DateTime RegisteredAt { get; set; }
    public DateTime? LastActiveAt { get; set; }
    public bool IsSuspended { get; set; }
    public DateTime? SuspendedUntil { get; set; }
    public string? SuspensionReason { get; set; }
    public UserActivitySummaryDto Stats { get; set; } = new();
}

/// <summary>
/// User activity summary (counts only)
/// </summary>
public class UserActivitySummaryDto
{
    public int Prompts { get; set; }
    public int Comments { get; set; }
    public int Votes { get; set; }
}

/// <summary>
/// Pagination metadata
/// </summary>
public class PaginationDto
{
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
    public bool HasNext { get; set; }
    public bool HasPrevious { get; set; }
}

// ============================================================================
// User Details DTOs
// ============================================================================

/// <summary>
/// Complete user details for admin view
/// </summary>
public class UserDetailsDto
{
    public string Id { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public List<string> Roles { get; set; } = new();
    public bool EmailConfirmed { get; set; }
    public DateTime? EmailVerifiedAt { get; set; }
    public DateTime RegisteredAt { get; set; }
    public DateTime? LastActiveAt { get; set; }
    public bool IsSuspended { get; set; }
    public DateTime? SuspendedUntil { get; set; }
    public string? SuspensionReason { get; set; }
    public UserDetailedStatsDto Stats { get; set; } = new();
    public List<UserActivityItemDto> RecentActivity { get; set; } = new();
    public List<ModerationHistoryItemDto> ModerationHistory { get; set; } = new();
}

/// <summary>
/// Detailed user statistics
/// </summary>
public class UserDetailedStatsDto
{
    public int Prompts { get; set; }
    public int Comments { get; set; }
    public int Votes { get; set; }
    public int TotalViews { get; set; }
    public double AverageRating { get; set; }
}

/// <summary>
/// User activity item (prompt created, comment posted, etc.)
/// </summary>
public class UserActivityItemDto
{
    public string Type { get; set; } = string.Empty; // PromptCreated, CommentPosted, VoteCast
    public DateTime Timestamp { get; set; }
    public Guid? TargetId { get; set; }
    public string? TargetTitle { get; set; }
}

/// <summary>
/// Moderation action performed on user's content
/// </summary>
public class ModerationHistoryItemDto
{
    public string Action { get; set; } = string.Empty; // ContentHidden, UserSuspended
    public string TargetType { get; set; } = string.Empty; // Prompt, Comment, User
    public Guid? TargetId { get; set; }
    public string? Reason { get; set; }
    public string ModeratorId { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
}

// ============================================================================
// User Suspension DTOs
// ============================================================================

/// <summary>
/// Command to suspend a user
/// </summary>
public class SuspendUserCommand
{
    public string Reason { get; set; } = string.Empty;
    public int DurationDays { get; set; }
    public bool NotifyUser { get; set; } = true;
}

/// <summary>
/// Result of suspension operation
/// </summary>
public class SuspensionResultDto
{
    public string UserId { get; set; } = string.Empty;
    public DateTime SuspendedAt { get; set; }
    public DateTime? SuspendedUntil { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string ModeratorId { get; set; } = string.Empty;
}

/// <summary>
/// Result of unsuspension operation
/// </summary>
public class UnsuspensionResultDto
{
    public string UserId { get; set; } = string.Empty;
    public DateTime UnsuspendedAt { get; set; }
    public string ModeratorId { get; set; } = string.Empty;
}

// ============================================================================
// User Activity History DTOs
// ============================================================================

/// <summary>
/// Paginated user activity history
/// </summary>
public class PaginatedUserActivityDto
{
    public string UserId { get; set; } = string.Empty;
    public List<UserActivityItemDto> Activities { get; set; } = new();
    public PaginationDto Pagination { get; set; } = new();
}
