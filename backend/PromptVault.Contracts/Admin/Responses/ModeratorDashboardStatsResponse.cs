namespace PromptVault.Contracts.Admin;

/// <summary>
/// Aggregate statistics for moderator analytics dashboard
/// </summary>
public class ModeratorDashboardStatsResponse
{
    /// <summary>
    /// Total number of users with Moderator role
    /// </summary>
    public int TotalModerators { get; set; }

    /// <summary>
    /// Total number of flags reviewed by all moderators in the last 30 days
    /// </summary>
    public int TotalFlagsReviewed { get; set; }

    /// <summary>
    /// Average response time in hours from flag creation to review, null if no flags reviewed
    /// </summary>
    public decimal? AverageResponseTimeHours { get; set; }

    /// <summary>
    /// Top performing moderator based on flags reviewed, null if no moderators
    /// </summary>
    public TopPerformerResponse? TopPerformer { get; set; }
}
