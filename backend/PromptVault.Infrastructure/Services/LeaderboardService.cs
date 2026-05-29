using Microsoft.EntityFrameworkCore;
using PromptVault.Application.Interfaces;
using PromptVault.Contracts.Users.Responses;
using PromptVault.Domain.Enums;
using PromptVault.Domain.ValueObjects;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Infrastructure.Services;

/// <summary>
/// Service for leaderboard and reputation tier operations.
/// FEATURE_026: Reputation tiers and leaderboard.
/// </summary>
public class LeaderboardService : ILeaderboardService
{
    private readonly PromptVaultDbContext _context;

    public LeaderboardService(PromptVaultDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    /// <summary>
    /// Gets the leaderboard with optional filtering and pagination.
    /// </summary>
    public async Task<LeaderboardResponse> GetLeaderboardAsync(
        int page = 1,
        int pageSize = 50,
        string? tierFilter = null,
        string? currentUserId = null,
        CancellationToken cancellationToken = default)
    {
        // Validate parameters
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 50;
        if (pageSize > 100) pageSize = 100;

        // Build base query for users with public profiles
        var query = _context.Auth0Users
            .Where(u => u.IsPublic)
            .AsNoTracking();

        // Apply tier filter if specified
        if (!string.IsNullOrEmpty(tierFilter) && Enum.TryParse<ReputationTier>(tierFilter, out var tier))
        {
            var minScore = tier.GetMinScore();
            var maxScore = tier.GetMaxScore();

            query = maxScore.HasValue
                ? query.Where(u => u.ReputationScore >= minScore && u.ReputationScore <= maxScore.Value)
                : query.Where(u => u.ReputationScore >= minScore);
        }

        // Get total count
        var totalCount = await query.CountAsync(cancellationToken);

        // Get paginated leaderboard
        var users = await query
            .OrderByDescending(u => u.ReputationScore)
            .ThenBy(u => u.UserName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(u => new
            {
                u.Id,
                u.UserName,
                u.DisplayName,
                u.AvatarUrl,
                u.ReputationScore
            })
            .ToListAsync(cancellationToken);

        // Get badge counts for these users
        var userIds = users.Select(u => u.Id).ToList();
        var badgeCounts = await _context.BadgeAwarded
            .Where(ba => userIds.Contains(ba.UserId))
            .GroupBy(ba => ba.UserId)
            .Select(g => new { UserId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.UserId, x => x.Count, cancellationToken);

        // Get stats from prompts and votes
        var promptStats = await _context.Prompts
            .Where(p => userIds.Contains(p.Ownership.OwnerUserId!))
            .GroupBy(p => p.Ownership.OwnerUserId)
            .Select(g => new
            {
                UserId = g.Key,
                PromptsCreated = g.Count()
            })
            .ToDictionaryAsync(x => x.UserId!, cancellationToken);

        var commentStats = await _context.Comments
            .Where(c => userIds.Contains(c.AuthorUserId!))
            .GroupBy(c => c.AuthorUserId)
            .Select(g => new
            {
                UserId = g.Key,
                CommentsPosted = g.Count()
            })
            .ToDictionaryAsync(x => x.UserId!, cancellationToken);

        // Calculate ranks (starting from the offset for this page)
        var startRank = (page - 1) * pageSize + 1;
        var leaders = users.Select((user, index) =>
        {
            var userTier = ReputationTierExtensions.GetTierForScore(user.ReputationScore);
            var userId = user.Id;

            return new LeaderboardEntryResponse
            {
                Rank = startRank + index,
                UserId = userId,
                Username = user.UserName ?? string.Empty,
                DisplayName = user.DisplayName,
                AvatarUrl = user.AvatarUrl,
                ReputationScore = user.ReputationScore,
                ReputationTier = userTier.GetDisplayName(),
                TierIcon = userTier.GetIconName(),
                PromptsCreated = promptStats.ContainsKey(userId) ? promptStats[userId].PromptsCreated : 0,
                CommentsPosted = commentStats.ContainsKey(userId) ? commentStats[userId].CommentsPosted : 0,
                BadgeCount = badgeCounts.ContainsKey(userId) ? badgeCounts[userId] : 0
            };
        }).ToList();

        // Get current user's entry if requested
        LeaderboardEntryResponse? currentUserEntry = null;
        if (!string.IsNullOrEmpty(currentUserId))
        {
            var userRank = await GetUserRankAsync(currentUserId, cancellationToken);
            if (userRank > 0)
            {
                var currentUser = await _context.Auth0Users
                    .Where(u => u.Id == currentUserId)
                    .Select(u => new
                    {
                        u.Id,
                        u.UserName,
                        u.DisplayName,
                        u.AvatarUrl,
                        u.ReputationScore
                    })
                    .FirstOrDefaultAsync(cancellationToken);

                if (currentUser != null)
                {
                    var currentUserTier = ReputationTierExtensions.GetTierForScore(currentUser.ReputationScore);
                    var badgeCount = badgeCounts.ContainsKey(currentUserId) ? badgeCounts[currentUserId] : 0;

                    currentUserEntry = new LeaderboardEntryResponse
                    {
                        Rank = userRank,
                        UserId = currentUser.Id,
                        Username = currentUser.UserName ?? string.Empty,
                        DisplayName = currentUser.DisplayName,
                        AvatarUrl = currentUser.AvatarUrl,
                        ReputationScore = currentUser.ReputationScore,
                        ReputationTier = currentUserTier.GetDisplayName(),
                        TierIcon = currentUserTier.GetIconName(),
                        PromptsCreated = promptStats.ContainsKey(currentUserId) ? promptStats[currentUserId].PromptsCreated : 0,
                        CommentsPosted = commentStats.ContainsKey(currentUserId) ? commentStats[currentUserId].CommentsPosted : 0,
                        BadgeCount = badgeCount
                    };
                }
            }
        }

        return new LeaderboardResponse
        {
            Leaders = leaders,
            CurrentUser = currentUserEntry,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            HasMore = totalCount > page * pageSize
        };
    }

    /// <summary>
    /// Gets reputation tier statistics.
    /// </summary>
    public async Task<ReputationTiersResponse> GetTierStatisticsAsync(CancellationToken cancellationToken = default)
    {
        var totalUsers = await _context.Auth0Users.CountAsync(cancellationToken);

        var tiers = new List<ReputationTierInfoResponse>();

        foreach (ReputationTier tier in Enum.GetValues(typeof(ReputationTier)))
        {
            var minScore = tier.GetMinScore();
            var maxScore = tier.GetMaxScore();

            var userCount = maxScore.HasValue
                ? await _context.Auth0Users
                    .Where(u => u.ReputationScore >= minScore && u.ReputationScore <= maxScore.Value)
                    .CountAsync(cancellationToken)
                : await _context.Auth0Users
                    .Where(u => u.ReputationScore >= minScore)
                    .CountAsync(cancellationToken);

            tiers.Add(new ReputationTierInfoResponse
            {
                Name = tier.GetDisplayName(),
                IconName = tier.GetIconName(),
                ColorClass = tier.GetColorClass(),
                MinScore = minScore,
                MaxScore = maxScore,
                UserCount = userCount
            });
        }

        return new ReputationTiersResponse
        {
            Tiers = tiers,
            TotalUsers = totalUsers
        };
    }

    /// <summary>
    /// Gets a user's current rank on the leaderboard.
    /// </summary>
    public async Task<int> GetUserRankAsync(string userId, CancellationToken cancellationToken = default)
    {
        var user = await _context.Auth0Users
            .Where(u => u.Id == userId)
            .Select(u => new { u.ReputationScore, u.UserName })
            .FirstOrDefaultAsync(cancellationToken);

        if (user == null)
            return 0;

        // Count how many users have higher reputation (or same reputation but come before alphabetically)
        var rank = await _context.Auth0Users
            .Where(u => u.IsPublic)
            .Where(u => u.ReputationScore > user.ReputationScore ||
                       (u.ReputationScore == user.ReputationScore && string.Compare(u.UserName, user.UserName) < 0))
            .CountAsync(cancellationToken);

        return rank + 1;
    }
}
