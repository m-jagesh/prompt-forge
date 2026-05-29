namespace PromptVault.Contracts.Insights.Responses;

/// <summary>
/// Response with power user tier distribution
/// </summary>
public class PowerUserDistributionResponse
{
    /// <summary>
    /// Count of power users at each tier
    /// </summary>
    public Dictionary<string, int> Distribution { get; set; } = new();
    
    /// <summary>
    /// Total power users
    /// </summary>
    public int TotalPowerUsers { get; set; }
}
