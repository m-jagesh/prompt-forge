namespace PromptVault.Contracts.Insights.Responses;

/// <summary>
/// Response for engagement score calculation operation
/// </summary>
public class EngagementScoreCalculatedResponse
{
    /// <summary>
    /// Success message
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// The calculated engagement score
    /// </summary>
    public EngagementScoreResponse? Score { get; set; }
}
