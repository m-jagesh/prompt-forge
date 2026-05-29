using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PromptVault.Domain.Aggregates;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Infrastructure.Services.Background;

/// <summary>
/// Background service for calculating and awarding badges
/// FEATURE_026: Public user profiles - Automated badge awarding
/// Runs daily at 3 AM to check badge criteria and award badges
/// </summary>
public class BadgeCalculationService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<BadgeCalculationService> _logger;
    private readonly TimeSpan _checkInterval = TimeSpan.FromHours(1); // Check every hour if it's time to run

    public BadgeCalculationService(
        IServiceProvider serviceProvider,
        ILogger<BadgeCalculationService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Badge Calculation Service started");

        // Run immediately on startup for development
        _logger.LogInformation("Running initial badge calculation on startup");
        try
        {
            await CalculateAndAwardBadgesAsync(stoppingToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in initial badge calculation");
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                // Development: Run every 5 minutes for testing
                // Production: Change to daily at 3 AM UTC
                var delay = TimeSpan.FromMinutes(5);
                _logger.LogInformation("Next badge calculation scheduled in {Delay}", delay);

                await Task.Delay(delay, stoppingToken);

                if (!stoppingToken.IsCancellationRequested)
                {
                    await CalculateAndAwardBadgesAsync(stoppingToken);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in Badge Calculation Service");
                // Wait an hour before retrying if there's an error
                await Task.Delay(_checkInterval, stoppingToken);
            }
        }

        _logger.LogInformation("Badge Calculation Service stopped");
    }

    private async Task CalculateAndAwardBadgesAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Starting badge calculation and awarding process");

        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<PromptVaultDbContext>();

        try
        {
            // Get all active badges
            var badges = await context.Badges
                .Where(b => b.IsActive)
                .ToListAsync(cancellationToken);

            _logger.LogInformation("Found {BadgeCount} active badges to check", badges.Count);

            // Process each badge type
            await AwardEngagementBadgesAsync(context, badges, cancellationToken);
            await AwardQualityBadgesAsync(context, badges, cancellationToken);
            await AwardMilestoneBadgesAsync(context, badges, cancellationToken);
            await AwardSocialBadgesAsync(context, badges, cancellationToken);

            // Recalculate reputation scores
            await RecalculateReputationScoresAsync(context, cancellationToken);

            _logger.LogInformation("Badge calculation and awarding process completed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during badge calculation");
            throw;
        }
    }

    private async Task AwardEngagementBadgesAsync(
        PromptVaultDbContext context,
        List<Badge> badges,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Checking engagement badges");

        var firstPromptBadge = badges.FirstOrDefault(b => b.Name == "First Prompt");
        var tenPromptsBadge = badges.FirstOrDefault(b => b.Name == "10 Prompts");
        var fiftyPromptsBadge = badges.FirstOrDefault(b => b.Name == "50 Prompts");
        var firstCommentBadge = badges.FirstOrDefault(b => b.Name == "First Comment");
        var activeContributorBadge = badges.FirstOrDefault(b => b.Name == "Active Contributor");

        // Get users who haven't received these badges yet
        var usersWithPromptCounts = await context.Auth0Users
            .Select(u => new
            {
                u.Id,
                PromptCount = context.Prompts.Count(p => p.Ownership.OwnerUserId == u.Id),
                CommentCount = context.Comments.Count(c => c.AuthorUserId == u.Id),
                ExistingBadges = context.BadgeAwarded
                    .Where(ba => ba.UserId == u.Id)
                    .Select(ba => ba.BadgeId)
                    .ToList()
            })
            .ToListAsync(cancellationToken);

        int badgesAwarded = 0;

        foreach (var user in usersWithPromptCounts)
        {
            // First Prompt
            if (firstPromptBadge != null && user.PromptCount >= 1 && !user.ExistingBadges.Contains(firstPromptBadge.Id))
            {
                await AwardBadgeAsync(context, user.Id, firstPromptBadge.Id, cancellationToken);
                badgesAwarded++;
            }

            // 10 Prompts
            if (tenPromptsBadge != null && user.PromptCount >= 10 && !user.ExistingBadges.Contains(tenPromptsBadge.Id))
            {
                await AwardBadgeAsync(context, user.Id, tenPromptsBadge.Id, cancellationToken);
                badgesAwarded++;
            }

            // 50 Prompts
            if (fiftyPromptsBadge != null && user.PromptCount >= 50 && !user.ExistingBadges.Contains(fiftyPromptsBadge.Id))
            {
                await AwardBadgeAsync(context, user.Id, fiftyPromptsBadge.Id, cancellationToken);
                badgesAwarded++;
            }

            // First Comment
            if (firstCommentBadge != null && user.CommentCount >= 1 && !user.ExistingBadges.Contains(firstCommentBadge.Id))
            {
                await AwardBadgeAsync(context, user.Id, firstCommentBadge.Id, cancellationToken);
                badgesAwarded++;
            }

            // Active Contributor (50 comments)
            if (activeContributorBadge != null && user.CommentCount >= 50 && !user.ExistingBadges.Contains(activeContributorBadge.Id))
            {
                await AwardBadgeAsync(context, user.Id, activeContributorBadge.Id, cancellationToken);
                badgesAwarded++;
            }
        }

        _logger.LogInformation("Awarded {Count} engagement badges", badgesAwarded);
    }

    private async Task AwardQualityBadgesAsync(
        PromptVaultDbContext context,
        List<Badge> badges,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Checking quality badges - skipping upvote-based badges (feature removed)");

        // Note: Upvote-based badges have been removed as part of removing the voting feature
        // Quality badges will need to be redefined based on other metrics (views, reactions, etc.)

        await Task.CompletedTask;
    }

    private async Task AwardMilestoneBadgesAsync(
        PromptVaultDbContext context,
        List<Badge> badges,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Checking milestone badges");

        var welcomeBadge = badges.FirstOrDefault(b => b.Name == "Welcome");
        var oneYearBadge = badges.FirstOrDefault(b => b.Name == "One Year");
        var powerUserBadge = badges.FirstOrDefault(b => b.Name == "Power User");
        var eliteBadge = badges.FirstOrDefault(b => b.Name == "Elite");

        var users = await context.Auth0Users
            .Select(u => new
            {
                u.Id,
                u.ReputationScore,
                CreatedAt = u.CreatedAt,
                ExistingBadges = context.BadgeAwarded
                    .Where(ba => ba.UserId == u.Id)
                    .Select(ba => ba.BadgeId)
                    .ToList()
            })
            .ToListAsync(cancellationToken);

        int badgesAwarded = 0;
        var now = DateTime.UtcNow;

        foreach (var user in users)
        {
            // Welcome (all users should have this)
            if (welcomeBadge != null && !user.ExistingBadges.Contains(welcomeBadge.Id))
            {
                await AwardBadgeAsync(context, user.Id, welcomeBadge.Id, cancellationToken);
                badgesAwarded++;
            }

            // One Year
            if (oneYearBadge != null && (now - user.CreatedAt).TotalDays >= 365 && !user.ExistingBadges.Contains(oneYearBadge.Id))
            {
                await AwardBadgeAsync(context, user.Id, oneYearBadge.Id, cancellationToken);
                badgesAwarded++;
            }

            // Power User (1000 reputation)
            if (powerUserBadge != null && user.ReputationScore >= 1000 && !user.ExistingBadges.Contains(powerUserBadge.Id))
            {
                await AwardBadgeAsync(context, user.Id, powerUserBadge.Id, cancellationToken);
                badgesAwarded++;
            }

            // Elite (5000 reputation)
            if (eliteBadge != null && user.ReputationScore >= 5000 && !user.ExistingBadges.Contains(eliteBadge.Id))
            {
                await AwardBadgeAsync(context, user.Id, eliteBadge.Id, cancellationToken);
                badgesAwarded++;
            }
        }

        _logger.LogInformation("Awarded {Count} milestone badges", badgesAwarded);
    }

    private async Task AwardSocialBadgesAsync(
        PromptVaultDbContext context,
        List<Badge> badges,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Checking social badges");

        var firstFollowerBadge = badges.FirstOrDefault(b => b.Name == "First Follower");
        var popularBadge = badges.FirstOrDefault(b => b.Name == "Popular");
        var influencerBadge = badges.FirstOrDefault(b => b.Name == "Influencer");
        var communityBuilderBadge = badges.FirstOrDefault(b => b.Name == "Community Builder");

        var users = await context.Auth0Users
            .Select(u => new
            {
                u.Id,
                u.FollowerCount,
                u.FollowingCount,
                ExistingBadges = context.BadgeAwarded
                    .Where(ba => ba.UserId == u.Id)
                    .Select(ba => ba.BadgeId)
                    .ToList()
            })
            .ToListAsync(cancellationToken);

        int badgesAwarded = 0;

        foreach (var user in users)
        {
            // First Follower
            if (firstFollowerBadge != null && user.FollowerCount >= 1 && !user.ExistingBadges.Contains(firstFollowerBadge.Id))
            {
                await AwardBadgeAsync(context, user.Id, firstFollowerBadge.Id, cancellationToken);
                badgesAwarded++;
            }

            // Popular (10 followers)
            if (popularBadge != null && user.FollowerCount >= 10 && !user.ExistingBadges.Contains(popularBadge.Id))
            {
                await AwardBadgeAsync(context, user.Id, popularBadge.Id, cancellationToken);
                badgesAwarded++;
            }

            // Influencer (50 followers)
            if (influencerBadge != null && user.FollowerCount >= 50 && !user.ExistingBadges.Contains(influencerBadge.Id))
            {
                await AwardBadgeAsync(context, user.Id, influencerBadge.Id, cancellationToken);
                badgesAwarded++;
            }

            // Community Builder (following 25 users)
            if (communityBuilderBadge != null && user.FollowingCount >= 25 && !user.ExistingBadges.Contains(communityBuilderBadge.Id))
            {
                await AwardBadgeAsync(context, user.Id, communityBuilderBadge.Id, cancellationToken);
                badgesAwarded++;
            }
        }

        _logger.LogInformation("Awarded {Count} social badges", badgesAwarded);
    }

    private async Task AwardBadgeAsync(
        PromptVaultDbContext context,
        string userId,
        BadgeId badgeId,
        CancellationToken cancellationToken)
    {
        try
        {
            var badgeAwarded = BadgeAwarded.Award(userId, badgeId);
            await context.BadgeAwarded.AddAsync(badgeAwarded, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Awarded badge {BadgeId} to user {UserId}", badgeId.Value, userId);

            // TODO: Trigger EmailOnBadgeAwarded notification
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error awarding badge {BadgeId} to user {UserId}", badgeId.Value, userId);
        }
    }

    private async Task RecalculateReputationScoresAsync(
        PromptVaultDbContext context,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Recalculating reputation scores");

        var users = await context.Auth0Users.ToListAsync(cancellationToken);

        foreach (var user in users)
        {
            // Calculate reputation:
            // - Prompts: +10 each
            // - Badges: variable points

            var promptCount = await context.Prompts
                .Where(p => p.Ownership.OwnerUserId == user.Id)
                .CountAsync(cancellationToken);

            var badgePoints = await context.BadgeAwarded
                .Where(ba => ba.UserId == user.Id)
                .Join(context.Badges, ba => ba.BadgeId, b => b.Id, (ba, b) => b.Points)
                .SumAsync(cancellationToken);

            var newReputationScore = (promptCount * 10) + badgePoints;

            if (user.ReputationScore != newReputationScore)
            {
                user.ReputationScore = newReputationScore;
                _logger.LogDebug("Updated reputation for user {UserId}: {OldScore} -> {NewScore}",
                    user.Id, user.ReputationScore, newReputationScore);
            }
        }

        await context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Reputation scores recalculated for {Count} users", users.Count);
    }
}
