using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PromptVault.Domain.Aggregates;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Infrastructure.Services;

/// <summary>
/// Service for identifying and managing power users
/// </summary>
public class PowerUserService
{
    private readonly PromptVaultDbContext _context;
    private readonly ILogger<PowerUserService> _logger;

    // Tier thresholds
    private const int PlatinumPromptsThreshold = 100;
    private const int PlatinumCommentsThreshold = 200;

    private const int GoldPromptsThreshold = 50;
    private const int GoldCommentsThreshold = 100;

    private const int SilverPromptsThreshold = 20;
    private const int SilverCommentsThreshold = 50;

    private const int BronzePromptsThreshold = 10;
    private const int BronzeCommentsThreshold = 25;

    public PowerUserService(
        PromptVaultDbContext context,
        ILogger<PowerUserService> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Identify and update power user status for a specific user
    /// </summary>
    public async Task<PowerUser?> IdentifyPowerUserAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Identifying power user status for user {UserId}", userId);

        // Get user's contribution metrics
        var metrics = await GetUserContributionMetricsAsync(userId, cancellationToken);

        // Determine if user qualifies as power user
        var tier = DetermineTier(metrics);

        if (tier == null)
        {
            // User doesn't qualify as power user
            var existing = await _context.PowerUsers
                .FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);

            if (existing != null)
            {
                _context.PowerUsers.Remove(existing);
                await _context.SaveChangesAsync(cancellationToken);
                _logger.LogInformation("User {UserId} no longer qualifies as power user", userId);
            }

            return null;
        }

        // Calculate contribution score
        var contributionScore = CalculateContributionScore(metrics);

        // Generate achievements and badges
        var achievements = GenerateAchievements(metrics);
        var badges = GenerateBadges(tier.Value, metrics);

        // Check if power user record exists
        var powerUser = await _context.PowerUsers
            .FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);

        if (powerUser != null)
        {
            // Update existing record
            powerUser.Tier = tier.Value;
            powerUser.ContributionScore = contributionScore;
            powerUser.PromptsCreated = metrics.PromptsCreated;
            powerUser.CommentsMade = metrics.CommentsMade;
            powerUser.Badges = JsonSerializer.Serialize(badges);
            powerUser.Achievements = JsonSerializer.Serialize(achievements);
            powerUser.UpdatedAt = DateTime.UtcNow;

            _context.PowerUsers.Update(powerUser);
        }
        else
        {
            // Create new power user record
            powerUser = new PowerUser
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Tier = tier.Value,
                ContributionScore = contributionScore,
                PromptsCreated = metrics.PromptsCreated,
                CommentsMade = metrics.CommentsMade,
                Badges = JsonSerializer.Serialize(badges),
                Achievements = JsonSerializer.Serialize(achievements),
                RecognizedAt = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.PowerUsers.Add(powerUser);
        }

        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Identified power user {UserId}: {Tier} tier with {Score} contribution score",
            userId, tier.Value, contributionScore);

        return powerUser;
    }

    /// <summary>
    /// Identify all power users
    /// </summary>
    public async Task<int> IdentifyAllPowerUsersAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Identifying all power users");

        // Get all user IDs
        var userIds = await _context.Auth0Users
            .Select(u => u.Id)
            .ToListAsync(cancellationToken);

        var count = 0;
        foreach (var userId in userIds)
        {
            try
            {
                var powerUser = await IdentifyPowerUserAsync(userId, cancellationToken);
                if (powerUser != null)
                {
                    count++;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error identifying power user for user {UserId}", userId);
            }
        }

        _logger.LogInformation("Identified {Count} power users", count);
        return count;
    }

    /// <summary>
    /// Get all power users with optional filtering
    /// </summary>
    public async Task<List<PowerUser>> GetPowerUsersAsync(
        PowerUserTier? tier = null,
        int skip = 0,
        int take = 100,
        CancellationToken cancellationToken = default)
    {
        var query = _context.PowerUsers.AsQueryable();

        if (tier.HasValue)
        {
            query = query.Where(p => p.Tier == tier.Value);
        }

        return await query
            .OrderByDescending(p => p.ContributionScore)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Get power users grouped by tier
    /// </summary>
    public async Task<Dictionary<PowerUserTier, int>> GetPowerUsersByTierAsync(
        CancellationToken cancellationToken = default)
    {
        var distribution = await _context.PowerUsers
            .GroupBy(p => p.Tier)
            .Select(g => new { Tier = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        return distribution.ToDictionary(d => d.Tier, d => d.Count);
    }

    /// <summary>
    /// Get leaderboard (top contributors)
    /// </summary>
    public async Task<List<PowerUser>> GetLeaderboardAsync(
        int count = 100,
        CancellationToken cancellationToken = default)
    {
        return await _context.PowerUsers
            .OrderByDescending(p => p.ContributionScore)
            .Take(count)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Get power user by user ID
    /// </summary>
    public async Task<PowerUser?> GetPowerUserAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        return await _context.PowerUsers
            .FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);
    }

    /// <summary>
    /// Add recognition badge to power user
    /// </summary>
    public async Task<bool> AddRecognitionAsync(
        string userId,
        string badgeName,
        CancellationToken cancellationToken = default)
    {
        var powerUser = await _context.PowerUsers
            .FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);

        if (powerUser == null)
        {
            return false;
        }

        var badges = string.IsNullOrEmpty(powerUser.Badges)
            ? new List<string>()
            : JsonSerializer.Deserialize<List<string>>(powerUser.Badges) ?? new List<string>();

        if (!badges.Contains(badgeName))
        {
            badges.Add(badgeName);
            powerUser.Badges = JsonSerializer.Serialize(badges);
            powerUser.UpdatedAt = DateTime.UtcNow;

            _context.PowerUsers.Update(powerUser);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Added badge {Badge} to power user {UserId}", badgeName, userId);
        }

        return true;
    }

    #region Private Helper Methods

    /// <summary>
    /// Get user's contribution metrics from database
    /// </summary>
    private async Task<UserContributionMetrics> GetUserContributionMetricsAsync(
        string userId,
        CancellationToken cancellationToken)
    {
        // Get prompts created
        var promptsCreated = await _context.Prompts
            .Where(p => p.Ownership.OwnerUserId == userId)
            .CountAsync(cancellationToken);

        // Get comments made
        var commentsMade = await _context.Comments
            .Where(c => c.AuthorUserId == userId)
            .CountAsync(cancellationToken);

        return new UserContributionMetrics
        {
            PromptsCreated = promptsCreated,
            CommentsMade = commentsMade
        };
    }

    /// <summary>
    /// Determine power user tier based on metrics
    /// </summary>
    private PowerUserTier? DetermineTier(UserContributionMetrics metrics)
    {
        // Platinum tier
        if (metrics.PromptsCreated >= PlatinumPromptsThreshold &&
            metrics.CommentsMade >= PlatinumCommentsThreshold)
        {
            return PowerUserTier.Platinum;
        }

        // Gold tier
        if (metrics.PromptsCreated >= GoldPromptsThreshold &&
            metrics.CommentsMade >= GoldCommentsThreshold)
        {
            return PowerUserTier.Gold;
        }

        // Silver tier
        if (metrics.PromptsCreated >= SilverPromptsThreshold &&
            metrics.CommentsMade >= SilverCommentsThreshold)
        {
            return PowerUserTier.Silver;
        }

        // Bronze tier
        if (metrics.PromptsCreated >= BronzePromptsThreshold &&
            metrics.CommentsMade >= BronzeCommentsThreshold)
        {
            return PowerUserTier.Bronze;
        }

        // Doesn't qualify
        return null;
    }

    /// <summary>
    /// Calculate contribution score
    /// </summary>
    private int CalculateContributionScore(UserContributionMetrics metrics)
    {
        // Weighted scoring: prompts are most valuable, then comments
        return (metrics.PromptsCreated * 100) +
               (metrics.CommentsMade * 5);
    }

    /// <summary>
    /// Generate achievements based on metrics
    /// </summary>
    private List<string> GenerateAchievements(UserContributionMetrics metrics)
    {
        var achievements = new List<string>();

        // Prompt milestones
        if (metrics.PromptsCreated >= 100) achievements.Add("Centurion Creator");
        else if (metrics.PromptsCreated >= 50) achievements.Add("Prolific Creator");
        else if (metrics.PromptsCreated >= 10) achievements.Add("Active Creator");

        // Comment milestones
        if (metrics.CommentsMade >= 500) achievements.Add("Discussion Leader");
        else if (metrics.CommentsMade >= 200) achievements.Add("Active Contributor");
        else if (metrics.CommentsMade >= 50) achievements.Add("Helpful Commenter");

        return achievements;
    }

    /// <summary>
    /// Generate badges based on tier and metrics
    /// </summary>
    private List<string> GenerateBadges(PowerUserTier tier, UserContributionMetrics metrics)
    {
        var badges = new List<string>
        {
            $"{tier} Power User"
        };

        // Special badges
        if (metrics.PromptsCreated >= 200)
        {
            badges.Add("Master Creator");
        }

        if (metrics.VotesReceived >= 2000)
        {
            badges.Add("Community Legend");
        }

        if (metrics.CommentsMade >= 1000)
        {
            badges.Add("Conversation Champion");
        }

        return badges;
    }

    #endregion

    /// <summary>
    /// Internal class to hold user contribution metrics
    /// </summary>
    private class UserContributionMetrics
    {
        public int PromptsCreated { get; set; }
        public int VotesReceived { get; set; }
        public int CommentsMade { get; set; }
    }
}
