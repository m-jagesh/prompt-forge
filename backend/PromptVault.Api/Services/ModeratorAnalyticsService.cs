using Microsoft.EntityFrameworkCore;
using PromptVault.Application.Interfaces;
using PromptVault.Contracts.Admin;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Api.Services;

/// <summary>
/// Service for calculating moderator statistics and retrieving moderator activity data
/// AUTH_MIGRATION Phase 3: Updated to use IUserService instead of UserManager
/// </summary>
public class ModeratorAnalyticsService : IModeratorAnalyticsService
{
    private readonly IUserService _userService;
    private readonly PromptVaultDbContext _dbContext;
    private readonly ILogger<ModeratorAnalyticsService> _logger;

    public ModeratorAnalyticsService(
        IUserService userService,
        PromptVaultDbContext dbContext,
        ILogger<ModeratorAnalyticsService> logger)
    {
        _userService = userService;
        _dbContext = dbContext;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<ModeratorDashboardStatsResponse> GetModeratorStatsAsync(CancellationToken cancellationToken = default)
    {
        // Get all moderators - AUTH_MIGRATION: Using IUserService
        var moderators = await _userService.GetUsersInRoleAsync("Moderator");
        var moderatorIds = moderators.Select(m => m.Id).ToList();

        if (!moderatorIds.Any())
        {
            return new ModeratorDashboardStatsResponse
            {
                TotalModerators = 0,
                TotalFlagsReviewed = 0,
                AverageResponseTimeHours = null,
                TopPerformer = null
            };
        }

        var thirtyDaysAgo = DateTime.UtcNow.AddDays(-30);

        // Get flags reviewed in last 30 days
        var reviewedFlags = await _dbContext.ModerationFlags
            .Where(f => f.ReviewedByUserId != null
                && moderatorIds.Contains(f.ReviewedByUserId)
                && f.ReviewedAt.HasValue
                && f.ReviewedAt.Value >= thirtyDaysAgo)
            .Select(f => new
            {
                f.ReviewedByUserId,
                f.ReviewedAt,
                f.CreatedAt
            })
            .ToListAsync(cancellationToken);

        var totalFlagsReviewed = reviewedFlags.Count;

        // Calculate average response time in hours
        var validResponseTimes = reviewedFlags
            .Where(f => f.ReviewedAt.HasValue)
            .Select(f => (f.ReviewedAt!.Value - f.CreatedAt).TotalHours)
            .Where(hours => hours >= 0)
            .ToList();

        decimal? avgResponseTime = validResponseTimes.Any()
            ? (decimal)validResponseTimes.Average()
            : null;

        // Find top performer
        var topPerformerData = reviewedFlags
            .GroupBy(f => f.ReviewedByUserId)
            .Select(g => new
            {
                UserId = g.Key,
                FlagCount = g.Count()
            })
            .OrderByDescending(x => x.FlagCount)
            .FirstOrDefault();

        TopPerformerResponse? topPerformer = null;
        if (topPerformerData != null)
        {
            var topUser = moderators.FirstOrDefault(m => m.Id == topPerformerData.UserId);
            if (topUser != null)
            {
                topPerformer = new TopPerformerResponse
                {
                    UserId = topUser.Id,
                    UserName = topUser.DisplayName ?? topUser.Email?.Split('@')[0] ?? "Unknown",
                    FlagsReviewed = topPerformerData.FlagCount
                };
            }
        }

        return new ModeratorDashboardStatsResponse
        {
            TotalModerators = moderatorIds.Count,
            TotalFlagsReviewed = totalFlagsReviewed,
            AverageResponseTimeHours = avgResponseTime,
            TopPerformer = topPerformer
        };
    }

    /// <inheritdoc />
    public async Task<ModeratorListResponse> GetAllModeratorsAsync(string? searchTerm = null, CancellationToken cancellationToken = default)
    {
        // Get all moderators - AUTH_MIGRATION: Using IUserService
        var moderators = await _userService.GetUsersInRoleAsync("Moderator");

        // Apply search filter
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var searchLower = searchTerm.ToLowerInvariant();
            moderators = moderators
                .Where(m => (m.DisplayName != null && m.DisplayName.ToLowerInvariant().Contains(searchLower))
                    || (m.Email != null && m.Email.ToLowerInvariant().Contains(searchLower)))
                .ToList();
        }

        if (!moderators.Any())
        {
            return new ModeratorListResponse
            {
                Moderators = Array.Empty<ModeratorListItemResponse>(),
                TotalCount = 0
            };
        }

        var moderatorIds = moderators.Select(m => m.Id).ToList();
        var thirtyDaysAgo = DateTime.UtcNow.AddDays(-30);

        // Get flag review counts for last 30 days
        var flagStats = await _dbContext.ModerationFlags
            .Where(f => f.ReviewedByUserId != null
                && moderatorIds.Contains(f.ReviewedByUserId)
                && f.ReviewedAt.HasValue
                && f.ReviewedAt.Value >= thirtyDaysAgo)
            .GroupBy(f => f.ReviewedByUserId)
            .Select(g => new
            {
                UserId = g.Key!,
                FlagsReviewed = g.Count(),
                LastReviewedAt = g.Max(f => f.ReviewedAt)
            })
            .ToListAsync(cancellationToken);

        // Get moderation action counts for last 30 days
        var actionStats = await _dbContext.ModerationActions
            .Where(a => moderatorIds.Contains(a.PerformedByUserId)
                && a.PerformedAt >= thirtyDaysAgo)
            .GroupBy(a => a.PerformedByUserId)
            .Select(g => new
            {
                UserId = g.Key,
                ActionsHide = g.Count(a => a.ActionType == "hide_prompt" || a.ActionType == "hide_comment"),
                ActionsUnhide = g.Count(a => a.ActionType == "unhide_prompt" || a.ActionType == "unhide_comment"),
                ActionsDismiss = g.Count(a => a.ActionType == "dismiss_flag"),
                LastActionAt = g.Max(a => a.PerformedAt)
            })
            .ToListAsync(cancellationToken);

        // AUTH_MIGRATION Phase 3+: Role assignments no longer tracked separately
        // Roles are now stored in User.Roles field (comma-separated)
        // All moderators already have "Moderator" role in their Roles field

        // Build response items - AUTH_MIGRATION: Using User entity properties
        var moderatorItems = moderators.Select(moderator =>
        {
            var flagStat = flagStats.FirstOrDefault(f => f.UserId == moderator.Id);
            var actionStat = actionStats.FirstOrDefault(a => a.UserId == moderator.Id);

            // Determine last active date
            DateTime? lastActiveDate = null;
            if (flagStat?.LastReviewedAt != null && actionStat?.LastActionAt != null)
            {
                lastActiveDate = flagStat.LastReviewedAt > actionStat.LastActionAt
                    ? flagStat.LastReviewedAt
                    : actionStat.LastActionAt;
            }
            else if (flagStat?.LastReviewedAt != null)
            {
                lastActiveDate = flagStat.LastReviewedAt;
            }
            else if (actionStat?.LastActionAt != null)
            {
                lastActiveDate = actionStat.LastActionAt;
            }

            return new ModeratorListItemResponse
            {
                UserId = moderator.Id,
                UserName = moderator.DisplayName ?? moderator.Email?.Split('@')[0] ?? "Unknown",
                Email = moderator.Email ?? "Unknown",
                AssignedDate = DateTime.UtcNow.AddDays(-30), // Default value - update with actual assignment tracking if available
                FlagsReviewed = flagStat?.FlagsReviewed ?? 0,
                ActionsHide = actionStat?.ActionsHide ?? 0,
                ActionsUnhide = actionStat?.ActionsUnhide ?? 0,
                ActionsDismiss = actionStat?.ActionsDismiss ?? 0,
                LastActiveDate = lastActiveDate
            };
        })
        .OrderByDescending(m => m.FlagsReviewed)
        .ToList();

        return new ModeratorListResponse
        {
            Moderators = moderatorItems,
            TotalCount = moderatorItems.Count
        };
    }
}
