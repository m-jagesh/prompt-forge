namespace PromptVault.Contracts.Insights.Responses;

/// <summary>
/// Response for cohort generation operation
/// </summary>
public class CohortGeneratedResponse
{
    /// <summary>
    /// Success message
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// The generated cohort data
    /// </summary>
    public CohortResponse? Cohort { get; set; }
}
