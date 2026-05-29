namespace PromptVault.Contracts.Insights.Requests;

/// <summary>
/// Request to generate cohort data
/// </summary>
public class GenerateCohortRequest
{
    /// <summary>
    /// Year (e.g., 2025)
    /// </summary>
    public int Year { get; set; }
    
    /// <summary>
    /// Month (1-12)
    /// </summary>
    public int Month { get; set; }
}
