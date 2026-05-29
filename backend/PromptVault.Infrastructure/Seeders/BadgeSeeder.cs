using Microsoft.EntityFrameworkCore;
using PromptVault.Domain.Aggregates;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Infrastructure.Seeders;

/// <summary>
/// Seeder for initial badge definitions
/// FEATURE_026: Public user profiles - Badge system initialization
/// </summary>
public class BadgeSeeder
{
    private readonly PromptVaultDbContext _context;

    public BadgeSeeder(PromptVaultDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Seeds the database with initial badge definitions
    /// </summary>
    public async Task SeedAsync()
    {
        // Check if badges already exist
        if (await _context.Badges.AnyAsync())
        {
            return; // Badges already seeded
        }

        var badges = GetInitialBadges();

        await _context.Badges.AddRangeAsync(badges);
        await _context.SaveChangesAsync();
    }

    private static List<Badge> GetInitialBadges()
    {
        var badges = new List<Badge>
        {
            // Engagement Badges (activity-based)
            Badge.Create(
                "First Prompt",
                "Created your first prompt",
                "star",
                "Create 1 prompt",
                BadgeCategory.Engagement,
                10
            ),
            Badge.Create(
                "10 Prompts",
                "Created 10 prompts",
                "zap",
                "Create 10 prompts",
                BadgeCategory.Engagement,
                50
            ),
            Badge.Create(
                "50 Prompts",
                "Created 50 prompts - you're on fire!",
                "flame",
                "Create 50 prompts",
                BadgeCategory.Engagement,
                200
            ),
            Badge.Create(
                "First Comment",
                "Posted your first comment",
                "message-circle",
                "Post 1 comment",
                BadgeCategory.Engagement,
                5
            ),
            Badge.Create(
                "Active Contributor",
                "Posted 50 comments",
                "message-square",
                "Post 50 comments",
                BadgeCategory.Engagement,
                100
            ),

            // Quality Badges (community recognition)
            Badge.Create("Quality Contributor", "Average rating of 4+ stars across 10+ prompts", "check-circle", "Maintain 4+ star average across 10+ prompts", BadgeCategory.Quality, 200),

            // Milestone Badges (achievement-based)
            Badge.Create("Welcome", "Joined PromptVault", "user-plus", "Create an account", BadgeCategory.Milestone, 5),
            Badge.Create("30 Day Streak", "Active for 30 consecutive days", "calendar", "Be active for 30 consecutive days", BadgeCategory.Milestone, 100),
            Badge.Create("One Year", "Member for one year", "cake", "Be a member for 365 days", BadgeCategory.Milestone, 250),
            Badge.Create("Power User", "Reached 1000 reputation points", "zap", "Reach 1000 reputation points", BadgeCategory.Milestone, 500),
            Badge.Create("Elite", "Reached 5000 reputation points", "crown", "Reach 5000 reputation points", BadgeCategory.Milestone, 1000),

            // Social Badges (community interaction)
            Badge.Create("First Follower", "Gained your first follower", "users", "Get 1 follower", BadgeCategory.Social, 10),
            Badge.Create("Popular", "Reached 10 followers", "user-check", "Get 10 followers", BadgeCategory.Social, 50),
            Badge.Create("Influencer", "Reached 50 followers", "star", "Get 50 followers", BadgeCategory.Social, 200),
            Badge.Create("Community Builder", "Following 25 users", "heart", "Follow 25 users", BadgeCategory.Social, 50),
            Badge.Create("Networking Pro", "Part of mutual follow relationships with 10 users", "link", "Have 10 mutual follow relationships", BadgeCategory.Social, 100),
        };

        return badges;
    }
}
