namespace PromptVault.Contracts.Insights.Responses;

/// <summary>
/// Response model for user cohort
/// </summary>
public class CohortResponse
{
    /// <summary>
    /// Cohort identifier (e.g., "2025-10")
    /// </summary>
    public required string CohortIdentifier { get; set; }
    
    /// <summary>
    /// Start date of the cohort
    /// </summary>
    public DateTime CohortStartDate { get; set; }
    
    /// <summary>
    /// Total users in this cohort
    /// </summary>
    public int TotalUsers { get; set; }
    
    /// <summary>
    /// Retention percentage after 1 day
    /// </summary>
    public decimal? RetentionDay1 { get; set; }
    
    /// <summary>
    /// Retention percentage after 1 week
    /// </summary>
    public decimal? RetentionWeek1 { get; set; }
    
    /// <summary>
    /// Retention percentage after 1 month
    /// </summary>
    public decimal? RetentionMonth1 { get; set; }
    
    /// <summary>
    /// Retention percentage after 3 months
    /// </summary>
    public decimal? RetentionMonth3 { get; set; }
    
    /// <summary>
    /// Retention percentage after 6 months
    /// </summary>
    public decimal? RetentionMonth6 { get; set; }
    
    /// <summary>
    /// When the cohort data was last updated
    /// </summary>
    public DateTime UpdatedAt { get; set; }
}
