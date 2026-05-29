namespace PromptVault.Application.DTOs;

/// <summary>
/// Complete dashboard statistics for admin overview
/// </summary>
public class DashboardStatsDto
{
    public UserStatsDto Users { get; set; } = new();
    public ContentStatsDto Content { get; set; } = new();
    public ModerationStatsDto Moderation { get; set; } = new();
    public ActivityStatsDto Activity { get; set; } = new();
    public DateTime GeneratedAt { get; set; }
}

/// <summary>
/// User statistics for dashboard
/// </summary>
public class UserStatsDto
{
    public int Total { get; set; }
    public PeriodCountsDto New { get; set; } = new();
    public PeriodCountsDto Active { get; set; } = new();
    public Dictionary<string, int> ByRole { get; set; } = new();
}

/// <summary>
/// Content statistics (prompts, comments, votes)
/// </summary>
public class ContentStatsDto
{
    public ContentTypeStatsDto Prompts { get; set; } = new();
    public ContentTypeStatsDto Comments { get; set; } = new();
    public VoteStatsDto Votes { get; set; } = new();
}

/// <summary>
/// Statistics for a specific content type (prompts or comments)
/// </summary>
public class ContentTypeStatsDto
{
    public int Total { get; set; }
    public int Visible { get; set; }
    public int Hidden { get; set; }
    public PeriodCountsDto New { get; set; } = new();
}

/// <summary>
/// Vote statistics
/// </summary>
public class VoteStatsDto
{
    public int Total { get; set; }
    public int Upvotes { get; set; }
    public int Downvotes { get; set; }
    public PeriodCountsDto New { get; set; } = new();
}

/// <summary>
/// Period-based counts (today, this week, this month)
/// </summary>
public class PeriodCountsDto
{
    public int Today { get; set; }
    public int ThisWeek { get; set; }
    public int ThisMonth { get; set; }
}

/// <summary>
/// Moderation statistics
/// </summary>
public class ModerationStatsDto
{
    public FlagStatsDto Flags { get; set; } = new();
    public HiddenContentStatsDto HiddenContent { get; set; } = new();
    public List<RecentModerationActionDto> RecentActions { get; set; } = new();
}

/// <summary>
/// Flag statistics
/// </summary>
public class FlagStatsDto
{
    public int Pending { get; set; }
    public int Resolved { get; set; }
    public int Dismissed { get; set; }
    public int Total { get; set; }
}

/// <summary>
/// Hidden content counts
/// </summary>
public class HiddenContentStatsDto
{
    public int Prompts { get; set; }
    public int Comments { get; set; }
    public int Total { get; set; }
}

/// <summary>
/// Recent moderation action summary
/// </summary>
public class RecentModerationActionDto
{
    public Guid Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public Guid TargetId { get; set; }
    public string TargetTitle { get; set; } = string.Empty;
    public string ModeratorId { get; set; } = string.Empty;
    public string ModeratorName { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public string? Reason { get; set; }
}

/// <summary>
/// Activity feed items (recent users and prompts)
/// </summary>
public class ActivityStatsDto
{
    public List<RecentUserDto> RecentUsers { get; set; } = new();
    public List<RecentPromptDto> RecentPrompts { get; set; } = new();
}

/// <summary>
/// Recent user registration
/// </summary>
public class RecentUserDto
{
    public string Id { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public DateTime RegisteredAt { get; set; }
    public string Role { get; set; } = "User";
    public int ActivityCount { get; set; }
}

/// <summary>
/// Recent prompt summary
/// </summary>
public class RecentPromptDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int Upvotes { get; set; }
    public int Downvotes { get; set; }
    public int Views { get; set; }
    public bool IsHidden { get; set; }
}

// ============================================================================
// Platform Analytics DTOs
// ============================================================================

/// <summary>
/// Platform growth and engagement analytics
/// </summary>
public class PlatformAnalyticsDto
{
    public AnalyticsPeriodDto Period { get; set; } = new();
    public GrowthAnalyticsDto Growth { get; set; } = new();
    public EngagementAnalyticsDto Engagement { get; set; } = new();
    public QualityAnalyticsDto Quality { get; set; } = new();
}

/// <summary>
/// Analytics period specification
/// </summary>
public class AnalyticsPeriodDto
{
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
    public string Granularity { get; set; } = "day"; // day|week|month
}

/// <summary>
/// Growth trends over time
/// </summary>
public class GrowthAnalyticsDto
{
    public List<TimeSeriesDataPoint> Users { get; set; } = new();
    public List<TimeSeriesDataPoint> Prompts { get; set; } = new();
    public List<TimeSeriesDataPoint> Comments { get; set; } = new();
}

/// <summary>
/// Time series data point for trend charts
/// </summary>
public class TimeSeriesDataPoint
{
    public string Date { get; set; } = string.Empty; // ISO 8601 date
    public int Count { get; set; }
    public int New { get; set; }
}

/// <summary>
/// User engagement metrics
/// </summary>
public class EngagementAnalyticsDto
{
    public List<DailyActiveUsersDataPoint> DailyActiveUsers { get; set; } = new();
    public double AverageVotesPerPrompt { get; set; }
    public double AverageCommentsPerPrompt { get; set; }
    public List<ViewsTrendDataPoint> PromptViewTrend { get; set; } = new();
}

/// <summary>
/// Daily active users data point
/// </summary>
public class DailyActiveUsersDataPoint
{
    public string Date { get; set; } = string.Empty;
    public int Count { get; set; }
}

/// <summary>
/// Views trend data point
/// </summary>
public class ViewsTrendDataPoint
{
    public string Date { get; set; } = string.Empty;
    public int TotalViews { get; set; }
}

/// <summary>
/// Content quality metrics
/// </summary>
public class QualityAnalyticsDto
{
    public double AveragePromptRating { get; set; }
    public Dictionary<int, int> RatingDistribution { get; set; } = new();
    public List<TopPromptDto> MostCopiedPrompts { get; set; } = new();
}

/// <summary>
/// Top prompt summary
/// </summary>
public class TopPromptDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int CopyCount { get; set; }
    public string Author { get; set; } = string.Empty;
}

// ============================================================================
// User Activity Analytics DTOs
// ============================================================================

/// <summary>
/// User activity analytics (top contributors)
/// </summary>
public class UserActivityAnalyticsDto
{
    public string Period { get; set; } = "30d"; // 7d|30d|90d|all
    public List<TopContributorDto> TopContributors { get; set; } = new();
    public UserRetentionDto UserRetention { get; set; } = new();
}

/// <summary>
/// Top contributor details
/// </summary>
public class TopContributorDto
{
    public string UserId { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Role { get; set; } = "User";
    public ContributorStatsDto Stats { get; set; } = new();
    public DateTime JoinedAt { get; set; }
}

/// <summary>
/// Contributor statistics
/// </summary>
public class ContributorStatsDto
{
    public int Prompts { get; set; }
    public int Comments { get; set; }
    public int Votes { get; set; }
    public int TotalActivity { get; set; }
    public double AvgPromptRating { get; set; }
    public int TotalViews { get; set; }
}

/// <summary>
/// User retention metrics
/// </summary>
public class UserRetentionDto
{
    public int Wau { get; set; } // Weekly Active Users
    public int Mau { get; set; } // Monthly Active Users
    public double ChurnRate { get; set; }
}
