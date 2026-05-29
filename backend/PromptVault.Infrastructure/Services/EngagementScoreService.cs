using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PromptVault.Domain.Aggregates;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Infrastructure.Services;

/// <summary>
/// Service for calculating and managing user engagement scores
/// </summary>
public class EngagementScoreService
{
    private readonly PromptVaultDbContext _context;
    private readonly ILogger<EngagementScoreService> _logger;

    // Scoring weights for engagement calculation
    private const int PromptsCreatedWeight = 10;
    private const int CommentsWeight = 5;
    private const int BookmarksWeight = 3;
    private const int DaysActiveWeight = 1;
    private const int CurrentStreakWeight = 5;

    // Activity level thresholds
    private const decimal PowerUserThreshold = 80m;
    private const decimal HighActivityThreshold = 60m;
    private const decimal MediumActivityThreshold = 30m;

    public EngagementScoreService(
        PromptVaultDbContext context,
        ILogger<EngagementScoreService> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Calculate engagement score for a specific user
    /// </summary>
    public async Task<UserEngagementScore> CalculateEngagementScoreAsync(string userId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Calculating engagement score for user {UserId}", userId);

        // Get user's activity metrics
        var metrics = await GetUserActivityMetricsAsync(userId, cancellationToken);

        // Calculate raw score
        var rawScore = CalculateRawScore(metrics);

        // Normalize to 0-100 scale (assuming max possible score is 1000)
        var normalizedScore = Math.Min(100m, (rawScore / 1000m) * 100m);

        // Determine activity level
        var activityLevel = DetermineActivityLevel(normalizedScore);

        // Check if record exists
        var existingScore = await _context.UserEngagementScores
            .FirstOrDefaultAsync(s => s.UserId == userId, cancellationToken);

        if (existingScore != null)
        {
            // Update existing record
            existingScore.EngagementScore = normalizedScore;
            existingScore.ActivityLevel = activityLevel;
            existingScore.PromptsCount = metrics.PromptsCount;
            existingScore.CommentsCount = metrics.CommentsCount;
            existingScore.BookmarksCount = metrics.BookmarksCount;
            existingScore.DaysActive = metrics.DaysActive;
            existingScore.CurrentStreak = metrics.CurrentStreak;
            existingScore.LastActivityDate = metrics.LastActivityDate;
            existingScore.CalculatedAt = DateTime.UtcNow;
            existingScore.UpdatedAt = DateTime.UtcNow;

            _context.UserEngagementScores.Update(existingScore);
        }
        else
        {
            // Create new record
            existingScore = new UserEngagementScore
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                EngagementScore = normalizedScore,
                ActivityLevel = activityLevel,
                PromptsCount = metrics.PromptsCount,
                CommentsCount = metrics.CommentsCount,
                BookmarksCount = metrics.BookmarksCount,
                DaysActive = metrics.DaysActive,
                CurrentStreak = metrics.CurrentStreak,
                LastActivityDate = metrics.LastActivityDate,
                CalculatedAt = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.UserEngagementScores.Add(existingScore);
        }

        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Calculated engagement score for user {UserId}: {Score} ({Level})",
            userId, normalizedScore, activityLevel);

        return existingScore;
    }

    /// <summary>
    /// Calculate engagement scores for all users
    /// </summary>
    public async Task<int> CalculateAllEngagementScoresAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Calculating engagement scores for all users");

        // Get all user IDs
        var userIds = await _context.Auth0Users
            .Select(u => u.Id)
            .ToListAsync(cancellationToken);

        var count = 0;
        foreach (var userId in userIds)
        {
            try
            {
                await CalculateEngagementScoreAsync(userId, cancellationToken);
                count++;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating engagement score for user {UserId}", userId);
            }
        }

        _logger.LogInformation("Calculated engagement scores for {Count} users", count);
        return count;
    }

    /// <summary>
    /// Get all engagement scores with optional filtering
    /// </summary>
    public async Task<List<UserEngagementScore>> GetEngagementScoresAsync(
        ActivityLevel? activityLevel = null,
        int? minScore = null,
        int? maxScore = null,
        int skip = 0,
        int take = 100,
        CancellationToken cancellationToken = default)
    {
        var query = _context.UserEngagementScores.AsQueryable();

        if (activityLevel.HasValue)
        {
            query = query.Where(s => s.ActivityLevel == activityLevel.Value);
        }

        if (minScore.HasValue)
        {
            query = query.Where(s => s.EngagementScore >= minScore.Value);
        }

        if (maxScore.HasValue)
        {
            query = query.Where(s => s.EngagementScore <= maxScore.Value);
        }

        return await query
            .OrderByDescending(s => s.EngagementScore)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Get engagement score for a specific user
    /// </summary>
    public async Task<UserEngagementScore?> GetUserEngagementScoreAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        return await _context.UserEngagementScores
            .FirstOrDefaultAsync(s => s.UserId == userId, cancellationToken);
    }

    /// <summary>
    /// Get engagement score distribution (count per activity level)
    /// </summary>
    public async Task<Dictionary<ActivityLevel, int>> GetEngagementDistributionAsync(
        CancellationToken cancellationToken = default)
    {
        var distribution = await _context.UserEngagementScores
            .GroupBy(s => s.ActivityLevel)
            .Select(g => new { Level = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        return distribution.ToDictionary(d => d.Level, d => d.Count);
    }

    /// <summary>
    /// Get top engaged users
    /// </summary>
    public async Task<List<UserEngagementScore>> GetTopEngagedUsersAsync(
        int count = 10,
        CancellationToken cancellationToken = default)
    {
        return await _context.UserEngagementScores
            .OrderByDescending(s => s.EngagementScore)
            .Take(count)
            .ToListAsync(cancellationToken);
    }

    #region Private Helper Methods

    /// <summary>
    /// Get activity metrics for a user from database
    /// </summary>
    private async Task<UserActivityMetrics> GetUserActivityMetricsAsync(
        string userId,
        CancellationToken cancellationToken)
    {
        // Get prompts count
        var promptsCount = await _context.Prompts
            .Where(p => p.Ownership.OwnerUserId == userId)
            .CountAsync(cancellationToken);

        // Get comments count
        var commentsCount = await _context.Comments
            .Where(c => c.AuthorUserId == userId)
            .CountAsync(cancellationToken);

        // Get bookmarks count
        var bookmarksCount = await _context.Bookmarks
            .Where(b => b.UserId == userId)
            .CountAsync(cancellationToken);

        // Get distinct activity dates
        var activityDates = new HashSet<DateTime>();

        // Add prompt creation dates
        var promptDates = await _context.Prompts
            .Where(p => p.Ownership.OwnerUserId == userId)
            .Select(p => p.CreatedAt.Date)
            .ToListAsync(cancellationToken);
        foreach (var date in promptDates) activityDates.Add(date);

        // Add comment dates
        var commentDates = await _context.Comments
            .Where(c => c.AuthorUserId == userId)
            .Select(c => c.CreatedAt.Date)
            .ToListAsync(cancellationToken);
        foreach (var date in commentDates) activityDates.Add(date);

        // Add vote dates
        // Calculate current streak
        var currentStreak = CalculateStreak(activityDates);

        // Get last activity date
        var lastActivityDate = activityDates.Any() ? activityDates.Max() : (DateTime?)null;

        return new UserActivityMetrics
        {
            PromptsCount = promptsCount,
            CommentsCount = commentsCount,
            BookmarksCount = bookmarksCount,
            DaysActive = activityDates.Count,
            CurrentStreak = currentStreak,
            LastActivityDate = lastActivityDate
        };
    }

    /// <summary>
    /// Calculate raw engagement score from metrics
    /// </summary>
    private decimal CalculateRawScore(UserActivityMetrics metrics)
    {
        var score = (metrics.PromptsCount * PromptsCreatedWeight) +
                    (metrics.CommentsCount * CommentsWeight) +
                    (metrics.BookmarksCount * BookmarksWeight) +
                    (metrics.DaysActive * DaysActiveWeight) +
                    (metrics.CurrentStreak * CurrentStreakWeight);

        return score;
    }

    /// <summary>
    /// Determine activity level based on engagement score
    /// </summary>
    private ActivityLevel DetermineActivityLevel(decimal score)
    {
        if (score >= PowerUserThreshold) return ActivityLevel.PowerUser;
        if (score >= HighActivityThreshold) return ActivityLevel.High;
        if (score >= MediumActivityThreshold) return ActivityLevel.Medium;
        return ActivityLevel.Low;
    }

    /// <summary>
    /// Calculate consecutive days streak
    /// </summary>
    private int CalculateStreak(HashSet<DateTime> activityDates)
    {
        if (!activityDates.Any()) return 0;

        var sortedDates = activityDates.OrderByDescending(d => d).ToList();
        var today = DateTime.UtcNow.Date;
        var streak = 0;

        // Check if user was active today or yesterday (grace period)
        if (sortedDates[0] < today.AddDays(-1))
        {
            return 0; // Streak broken
        }

        // Count consecutive days
        var expectedDate = sortedDates[0];
        foreach (var date in sortedDates)
        {
            if (date == expectedDate)
            {
                streak++;
                expectedDate = expectedDate.AddDays(-1);
            }
            else if (date < expectedDate)
            {
                break; // Streak broken
            }
        }

        return streak;
    }

    #endregion

    /// <summary>
    /// Internal class to hold user activity metrics
    /// </summary>
    private class UserActivityMetrics
    {
        public int PromptsCount { get; set; }
        public int CommentsCount { get; set; }
        public int VotesGivenCount { get; set; }
        public int BookmarksCount { get; set; }
        public int DaysActive { get; set; }
        public int CurrentStreak { get; set; }
        public DateTime? LastActivityDate { get; set; }
    }
}
