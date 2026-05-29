namespace PromptVault.Contracts.Insights.Responses;

/// <summary>
/// Response with engagement score distribution
/// </summary>
public class EngagementDistributionResponse
{
    /// <summary>
    /// Count of users at each activity level
    /// </summary>
    public Dictionary<string, int> Distribution { get; set; } = new();
    
    /// <summary>
    /// Total users with engagement scores
    /// </summary>
    public int TotalUsers { get; set; }
}
