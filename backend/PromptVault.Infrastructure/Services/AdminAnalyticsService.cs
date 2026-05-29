using Microsoft.EntityFrameworkCore;
using PromptVault.Application.DTOs;
using PromptVault.Application.Interfaces;
using PromptVault.Domain.Aggregates.Moderation;
using PromptVault.Domain.Entities;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Infrastructure.Services;

/// <summary>
/// Implementation of admin analytics service.
/// Provides aggregated metrics for admin dashboard, platform analytics, and user activity.
/// AUTH_MIGRATION Phase 2: Updated to use Auth0Users instead of ASP.NET Identity UserManager
/// </summary>
public class AdminAnalyticsService : IAdminAnalyticsService
{
    private readonly PromptVaultDbContext _context;
    private readonly IUserService _userService;

    public AdminAnalyticsService(
        PromptVaultDbContext context,
        IUserService userService)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _userService = userService ?? throw new ArgumentNullException(nameof(userService));
    }

    /// <summary>
    /// Get complete dashboard statistics for admin overview.
    /// Aggregates user, content, moderation, and activity metrics.
    /// </summary>
    public async Task<DashboardStatsDto> GetDashboardStatsAsync(CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var today = now.Date;
        var weekStart = today.AddDays(-(int)today.DayOfWeek);
        var monthStart = new DateTime(now.Year, now.Month, 1);

        // User statistics - using Auth0Users
        var allUsers = await _context.Auth0Users.AsNoTracking().ToListAsync(ct);
        var userStats = new UserStatsDto
        {
            Total = allUsers.Count,
            New = new PeriodCountsDto
            {
                Today = allUsers.Count(u => u.CreatedAt >= today),
                ThisWeek = allUsers.Count(u => u.CreatedAt >= weekStart),
                ThisMonth = allUsers.Count(u => u.CreatedAt >= monthStart)
            },
            Active = new PeriodCountsDto
            {
                Today = allUsers.Count(u => u.LastLoginAt >= today),
                ThisWeek = allUsers.Count(u => u.LastLoginAt >= weekStart),
                ThisMonth = allUsers.Count(u => u.LastLoginAt >= monthStart)
            },
            ByRole = new Dictionary<string, int>()
        };

        // Count users by role - using Roles field in User entity
        userStats.ByRole["admin"] = allUsers.Count(u => u.Roles.Contains("Admin"));
        userStats.ByRole["moderator"] = allUsers.Count(u => u.Roles.Contains("Moderator"));
        userStats.ByRole["user"] = allUsers.Count(u => !u.Roles.Contains("Admin") && !u.Roles.Contains("Moderator"));

        // Prompt statistics
        var allPrompts = await _context.Prompts.AsNoTracking().ToListAsync(ct);
        var promptStats = new ContentTypeStatsDto
        {
            Total = allPrompts.Count,
            Visible = allPrompts.Count(p => !p.ModerationInfo.IsHidden),
            Hidden = allPrompts.Count(p => p.ModerationInfo.IsHidden),
            New = new PeriodCountsDto
            {
                Today = allPrompts.Count(p => p.CreatedAt >= today),
                ThisWeek = allPrompts.Count(p => p.CreatedAt >= weekStart),
                ThisMonth = allPrompts.Count(p => p.CreatedAt >= monthStart)
            }
        };

        // Comment statistics
        var allComments = await _context.Comments.AsNoTracking().ToListAsync(ct);
        var commentStats = new ContentTypeStatsDto
        {
            Total = allComments.Count,
            Visible = allComments.Count(c => !c.IsHidden),
            Hidden = allComments.Count(c => c.IsHidden),
            New = new PeriodCountsDto
            {
                Today = allComments.Count(c => c.CreatedAt >= today),
                ThisWeek = allComments.Count(c => c.CreatedAt >= weekStart),
                ThisMonth = allComments.Count(c => c.CreatedAt >= monthStart)
            }
        };

        // Moderation statistics
        var allFlags = await _context.ModerationFlags.AsNoTracking().ToListAsync(ct);
        var flagStats = new FlagStatsDto
        {
            Pending = allFlags.Count(f => f.Status == FlagStatus.Pending),
            Resolved = allFlags.Count(f => f.Status == FlagStatus.Actioned),
            Dismissed = allFlags.Count(f => f.Status == FlagStatus.Dismissed),
            Total = allFlags.Count
        };

        var hiddenContentStats = new HiddenContentStatsDto
        {
            Prompts = promptStats.Hidden,
            Comments = commentStats.Hidden,
            Total = promptStats.Hidden + commentStats.Hidden
        };

        // Recent moderation actions (last 10)
        var moderationActionsQuery = await _context.ModerationActions
            .AsNoTracking()
            .OrderByDescending(a => a.PerformedAt)
            .Take(10)
            .ToListAsync(ct);

        var recentActions = moderationActionsQuery
            .Select(a => new RecentModerationActionDto
            {
                Id = a.Id,
                Type = a.ActionType,
                TargetId = Guid.TryParse(a.TargetId, out var tid) ? tid : Guid.Empty,
                TargetTitle = a.TargetTitle ?? "Unknown",
                ModeratorId = a.PerformedByUserId,
                ModeratorName = "Admin", // Will be populated later
                Timestamp = a.PerformedAt,
                Reason = a.Reason
            })
            .Take(10)
            .ToList();

        // Recent users (last 10 registered) - using Auth0Users
        var recentUsers = await _context.Auth0Users
            .AsNoTracking()
            .OrderByDescending(u => u.CreatedAt)
            .Take(10)
            .Select(u => new RecentUserDto
            {
                Id = u.Id,
                Username = u.DisplayName ?? u.Email ?? "Unknown",
                RegisteredAt = u.CreatedAt,
                Role = u.Roles.Contains("Admin") ? "Admin" : u.Roles.Contains("Moderator") ? "Moderator" : "User",
                ActivityCount = _context.Prompts.Count(p => p.Ownership.OwnerUserId == u.Id) +
                               _context.Comments.Count(c => c.AuthorUserId == u.Id)
            })
            .ToListAsync(ct);

        // Recent prompts (last 10 created)
        var recentPrompts = await _context.Prompts
            .AsNoTracking()
            .OrderByDescending(p => p.CreatedAt)
            .Take(10)
            .Select(p => new RecentPromptDto
            {
                Id = p.Id.Value,
                Title = p.Title.Value,
                Author = p.Ownership.OwnerName ?? "Anonymous",
                CreatedAt = p.CreatedAt,
                Views = p.ViewCount,
                IsHidden = p.ModerationInfo.IsHidden
            })
            .ToListAsync(ct);

        return new DashboardStatsDto
        {
            Users = userStats,
            Content = new ContentStatsDto
            {
                Prompts = promptStats,
                Comments = commentStats
            },
            Moderation = new ModerationStatsDto
            {
                Flags = flagStats,
                HiddenContent = hiddenContentStats,
                RecentActions = recentActions
            },
            Activity = new ActivityStatsDto
            {
                RecentUsers = recentUsers,
                RecentPrompts = recentPrompts
            },
            GeneratedAt = now
        };
    }

    /// <summary>
    /// Get platform analytics with growth trends and engagement metrics.
    /// Supports date range filtering and different granularities (day/week/month).
    /// </summary>
    public async Task<PlatformAnalyticsDto> GetPlatformAnalyticsAsync(
        DateTime startDate,
        DateTime endDate,
        string granularity = "day",
        CancellationToken ct = default)
    {
        // Growth trends - using Auth0Users
        var usersByDate = await _context.Auth0Users
            .AsNoTracking()
            .Where(u => u.CreatedAt >= startDate && u.CreatedAt <= endDate)
            .OrderBy(u => u.CreatedAt)
            .ToListAsync(ct);

        var promptsByDate = await _context.Prompts
            .AsNoTracking()
            .Where(p => p.CreatedAt >= startDate && p.CreatedAt <= endDate)
            .OrderBy(p => p.CreatedAt)
            .ToListAsync(ct);

        var commentsByDate = await _context.Comments
            .AsNoTracking()
            .Where(c => c.CreatedAt >= startDate && c.CreatedAt <= endDate)
            .OrderBy(c => c.CreatedAt)
            .ToListAsync(ct);

        // Group by date
        var userGrowth = usersByDate
            .GroupBy(u => u.CreatedAt.Date)
            .Select(g => new TimeSeriesDataPoint
            {
                Date = g.Key.ToString("yyyy-MM-dd"),
                Count = g.Count(),
                New = g.Count()
            })
            .ToList();

        var promptGrowth = promptsByDate
            .GroupBy(p => p.CreatedAt.Date)
            .Select(g => new TimeSeriesDataPoint
            {
                Date = g.Key.ToString("yyyy-MM-dd"),
                Count = g.Count(),
                New = g.Count()
            })
            .ToList();

        var commentGrowth = commentsByDate
            .GroupBy(c => c.CreatedAt.Date)
            .Select(g => new TimeSeriesDataPoint
            {
                Date = g.Key.ToString("yyyy-MM-dd"),
                Count = g.Count(),
                New = g.Count()
            })
            .ToList();

        // Engagement metrics
        var totalPrompts = await _context.Prompts.CountAsync(ct);
        var totalComments = await _context.Comments.CountAsync(ct);

        var avgCommentsPerPrompt = totalPrompts > 0 ? (double)totalComments / totalPrompts : 0;

        // Daily active users - using Auth0Users
        var activeUsers = await _context.Auth0Users
            .AsNoTracking()
            .Where(u => u.LastLoginAt.HasValue && u.LastLoginAt >= startDate && u.LastLoginAt <= endDate)
            .ToListAsync(ct);

        var dauData = activeUsers
            .GroupBy(u => u.LastLoginAt!.Value.Date)
            .Select(g => new DailyActiveUsersDataPoint
            {
                Date = g.Key.ToString("yyyy-MM-dd"),
                Count = g.Count()
            })
            .ToList();

        // Views trend
        var viewsTrend = await _context.PromptViews
            .AsNoTracking()
            .Where(v => v.ViewedAt >= startDate && v.ViewedAt <= endDate)
            .GroupBy(v => v.ViewedAt.Date)
            .Select(g => new ViewsTrendDataPoint
            {
                Date = g.Key.ToString("yyyy-MM-dd"),
                TotalViews = g.Count()
            })
            .ToListAsync(ct);

        // Quality metrics
        var avgRating = await _context.Ratings.AverageAsync(r => (double?)r.RatingValue, ct) ?? 0;

        var ratingDist = await _context.Ratings
            .GroupBy(r => r.RatingValue)
            .Select(g => new { Rating = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Rating, x => x.Count, ct);

        var mostCopied = await _context.Prompts
            .AsNoTracking()
            .OrderByDescending(p => p.CopyCount)
            .Take(10)
            .Select(p => new TopPromptDto
            {
                Id = p.Id.Value,
                Title = p.Title.Value,
                CopyCount = p.CopyCount,
                Author = p.Ownership.OwnerName ?? "Anonymous"
            })
            .ToListAsync(ct);

        return new PlatformAnalyticsDto
        {
            Period = new AnalyticsPeriodDto
            {
                Start = startDate,
                End = endDate,
                Granularity = granularity
            },
            Growth = new GrowthAnalyticsDto
            {
                Users = userGrowth,
                Prompts = promptGrowth,
                Comments = commentGrowth
            },
            Engagement = new EngagementAnalyticsDto
            {
                DailyActiveUsers = dauData,
                AverageCommentsPerPrompt = avgCommentsPerPrompt,
                PromptViewTrend = viewsTrend
            },
            Quality = new QualityAnalyticsDto
            {
                AveragePromptRating = avgRating,
                RatingDistribution = ratingDist,
                MostCopiedPrompts = mostCopied
            }
        };
    }

    /// <summary>
    /// Get user activity analytics showing top contributors and retention metrics.
    /// </summary>
    public async Task<UserActivityAnalyticsDto> GetUserActivityAnalyticsAsync(
        string period = "30d",
        string sortBy = "activity",
        int limit = 50,
        CancellationToken ct = default)
    {
        // Calculate date range based on period
        var now = DateTime.UtcNow;
        var startDate = period switch
        {
            "7d" => now.AddDays(-7),
            "30d" => now.AddDays(-30),
            "90d" => now.AddDays(-90),
            _ => DateTime.MinValue // "all"
        };

        // Get users with their activity counts - using Auth0Users
        var users = await _context.Auth0Users
            .AsNoTracking()
            .Where(u => period == "all" || u.CreatedAt >= startDate)
            .Take(limit)
            .ToListAsync(ct);

        var topContributors = new List<TopContributorDto>();

        foreach (var user in users)
        {
            var promptCount = await _context.Prompts.CountAsync(p => p.Ownership.OwnerUserId == user.Id, ct);
            var commentCount = await _context.Comments.CountAsync(c => c.AuthorUserId == user.Id, ct);

            var avgRating = await _context.Ratings
                .Where(r => _context.Prompts.Any(p => p.Id == r.PromptId && p.Ownership.OwnerUserId == user.Id))
                .AverageAsync(r => (double?)r.RatingValue, ct) ?? 0;

            var totalViews = await _context.Prompts
                .Where(p => p.Ownership.OwnerUserId == user.Id)
                .SumAsync(p => p.ViewCount, ct);

            topContributors.Add(new TopContributorDto
            {
                UserId = user.Id,
                Username = user.DisplayName ?? user.Email ?? "Unknown",
                Role = user.Roles.Contains("Admin") ? "Admin" : user.Roles.Contains("Moderator") ? "Moderator" : "User",
                Stats = new ContributorStatsDto
                {
                    Prompts = promptCount,
                    Comments = commentCount,
                    TotalActivity = promptCount + commentCount,
                    AvgPromptRating = avgRating,
                    TotalViews = totalViews
                },
                JoinedAt = user.CreatedAt
            });
        }

        // Sort based on sortBy parameter
        topContributors = sortBy switch
        {
            "prompts" => topContributors.OrderByDescending(c => c.Stats.Prompts).ToList(),
            "comments" => topContributors.OrderByDescending(c => c.Stats.Comments).ToList(),
            _ => topContributors.OrderByDescending(c => c.Stats.TotalActivity).ToList()
        };

        // Calculate retention metrics - using Auth0Users
        var weekAgo = now.AddDays(-7);
        var monthAgo = now.AddDays(-30);

        var wau = await _context.Auth0Users.CountAsync(u => u.LastLoginAt >= weekAgo, ct);
        var mau = await _context.Auth0Users.CountAsync(u => u.LastLoginAt >= monthAgo, ct);
        var totalUsers = await _context.Auth0Users.CountAsync(ct);

        // Simplified churn rate: users who haven't logged in for 30+ days
        var churnedUsers = await _context.Auth0Users.CountAsync(u => u.LastLoginAt < monthAgo, ct);
        var churnRate = totalUsers > 0 ? (double)churnedUsers / totalUsers : 0;

        return new UserActivityAnalyticsDto
        {
            Period = period,
            TopContributors = topContributors,
            UserRetention = new UserRetentionDto
            {
                Wau = wau,
                Mau = mau,
                ChurnRate = churnRate
            }
        };
    }
}
