namespace PromptVault.Contracts.Insights.Requests;

/// <summary>
/// Request to calculate engagement scores
/// </summary>
public class CalculateEngagementScoresRequest
{
    /// <summary>
    /// Optional specific user ID to calculate for. If null, calculates for all users.
    /// </summary>
    public string? UserId { get; set; }
}
