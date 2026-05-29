namespace PromptVault.Domain.Enums;

/// <summary>
/// Reputation tier levels based on user's reputation score.
/// FEATURE_026: Gamification - reputation tiers.
/// </summary>
public enum ReputationTier
{
    /// <summary>
    /// 0-99 points: New users just getting started
    /// </summary>
    Newcomer = 0,

    /// <summary>
    /// 100-499 points: Active users contributing regularly
    /// </summary>
    Contributor = 100,

    /// <summary>
    /// 500-999 points: Established community members
    /// </summary>
    ActiveMember = 500,

    /// <summary>
    /// 1000-2499 points: Highly engaged contributors
    /// </summary>
    ValuedContributor = 1000,

    /// <summary>
    /// 2500-4999 points: Domain experts with significant impact
    /// </summary>
    Expert = 2500,

    /// <summary>
    /// 5000+ points: Legendary contributors
    /// </summary>
    Legend = 5000
}

/// <summary>
/// Extension methods for ReputationTier enum.
/// </summary>
public static class ReputationTierExtensions
{
    /// <summary>
    /// Gets the reputation tier for a given score.
    /// </summary>
    public static ReputationTier GetTierForScore(int score)
    {
        if (score >= 5000) return ReputationTier.Legend;
        if (score >= 2500) return ReputationTier.Expert;
        if (score >= 1000) return ReputationTier.ValuedContributor;
        if (score >= 500) return ReputationTier.ActiveMember;
        if (score >= 100) return ReputationTier.Contributor;
        return ReputationTier.Newcomer;
    }

    /// <summary>
    /// Gets the display name for a tier.
    /// </summary>
    public static string GetDisplayName(this ReputationTier tier)
    {
        return tier switch
        {
            ReputationTier.Newcomer => "Newcomer",
            ReputationTier.Contributor => "Contributor",
            ReputationTier.ActiveMember => "Active Member",
            ReputationTier.ValuedContributor => "Valued Contributor",
            ReputationTier.Expert => "Expert",
            ReputationTier.Legend => "Legend",
            _ => "Unknown"
        };
    }

    /// <summary>
    /// Gets the icon name for a tier.
    /// </summary>
    public static string GetIconName(this ReputationTier tier)
    {
        return tier switch
        {
            ReputationTier.Newcomer => "Sprout",
            ReputationTier.Contributor => "Star",
            ReputationTier.ActiveMember => "Zap",
            ReputationTier.ValuedContributor => "Award",
            ReputationTier.Expert => "Crown",
            ReputationTier.Legend => "Trophy",
            _ => "Circle"
        };
    }

    /// <summary>
    /// Gets the color class for a tier.
    /// </summary>
    public static string GetColorClass(this ReputationTier tier)
    {
        return tier switch
        {
            ReputationTier.Newcomer => "text-gray-500",
            ReputationTier.Contributor => "text-blue-500",
            ReputationTier.ActiveMember => "text-green-500",
            ReputationTier.ValuedContributor => "text-purple-500",
            ReputationTier.Expert => "text-orange-500",
            ReputationTier.Legend => "text-yellow-500",
            _ => "text-gray-400"
        };
    }

    /// <summary>
    /// Gets the minimum score required for this tier.
    /// </summary>
    public static int GetMinScore(this ReputationTier tier)
    {
        return (int)tier;
    }

    /// <summary>
    /// Gets the maximum score for this tier (null for Legend which is unbounded).
    /// </summary>
    public static int? GetMaxScore(this ReputationTier tier)
    {
        return tier switch
        {
            ReputationTier.Newcomer => 99,
            ReputationTier.Contributor => 499,
            ReputationTier.ActiveMember => 999,
            ReputationTier.ValuedContributor => 2499,
            ReputationTier.Expert => 4999,
            ReputationTier.Legend => null,
            _ => null
        };
    }
}
