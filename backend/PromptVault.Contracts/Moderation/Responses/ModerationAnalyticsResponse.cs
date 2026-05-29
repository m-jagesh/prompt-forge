namespace PromptVault.Contracts.Moderation.Responses;

/// <summary>
/// Analytics data for moderation activity and platform health metrics
/// </summary>
public class ModerationAnalyticsResponse
{
    /// <summary>
    /// Start date of the analytics period (UTC)
    /// </summary>
    public DateTime StartDate { get; set; }

    /// <summary>
    /// End date of the analytics period (UTC)
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// Total number of flags submitted during the period
    /// </summary>
    public int TotalFlags { get; set; }

    /// <summary>
    /// Number of flags currently pending review
    /// </summary>
    public int PendingFlags { get; set; }

    /// <summary>
    /// Number of flags resolved (approved) during the period
    /// </summary>
    public int ResolvedFlags { get; set; }

    /// <summary>
    /// Number of flags dismissed during the period
    /// </summary>
    public int DismissedFlags { get; set; }

    /// <summary>
    /// Breakdown of flags by reason
    /// </summary>
    public List<FlagReasonCount> FlagsByReason { get; set; } = new();

    /// <summary>
    /// Daily flag submission counts for trend visualization
    /// </summary>
    public List<DailyFlagCount> DailyFlagCounts { get; set; } = new();

    /// <summary>
    /// Average time in hours between flag submission and resolution
    /// </summary>
    public double? AverageResolutionTimeHours { get; set; }

    /// <summary>
    /// Moderator activity summary
    /// </summary>
    public List<ModeratorActivity> ModeratorActivities { get; set; } = new();

    /// <summary>
    /// Resolution rate percentage (resolved / (resolved + dismissed))
    /// </summary>
    public double ResolutionRatePercentage { get; set; }
}

/// <summary>
/// Count of flags by specific reason
/// </summary>
public class FlagReasonCount
{
    /// <summary>
    /// The flag reason
    /// </summary>
    public string Reason { get; set; } = string.Empty;

    /// <summary>
    /// Number of flags with this reason
    /// </summary>
    public int Count { get; set; }

    /// <summary>
    /// Percentage of total flags
    /// </summary>
    public double Percentage { get; set; }
}

/// <summary>
/// Flag submission count for a specific day
/// </summary>
public class DailyFlagCount
{
    /// <summary>
    /// Date (UTC)
    /// </summary>
    public DateTime Date { get; set; }

    /// <summary>
    /// Number of flags submitted on this date
    /// </summary>
    public int Count { get; set; }
}

/// <summary>
/// Activity summary for a specific moderator
/// </summary>
public class ModeratorActivity
{
    /// <summary>
    /// Moderator user ID
    /// </summary>
    public string ModeratorUserId { get; set; } = string.Empty;

    /// <summary>
    /// Moderator display name or email
    /// </summary>
    public string ModeratorName { get; set; } = string.Empty;

    /// <summary>
    /// Total number of flags reviewed by this moderator
    /// </summary>
    public int TotalReviewed { get; set; }

    /// <summary>
    /// Number of flags resolved (approved) by this moderator
    /// </summary>
    public int Resolved { get; set; }

    /// <summary>
    /// Number of flags dismissed by this moderator
    /// </summary>
    public int Dismissed { get; set; }

    /// <summary>
    /// Average review time in hours for this moderator
    /// </summary>
    public double? AverageReviewTimeHours { get; set; }
}
