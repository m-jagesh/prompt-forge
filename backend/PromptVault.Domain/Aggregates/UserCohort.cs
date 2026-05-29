namespace PromptVault.Domain.Aggregates;

/// <summary>
/// Represents a user cohort for retention analysis
/// </summary>
public class UserCohort
{
    /// <summary>
    /// Primary key
    /// </summary>
    public Guid Id { get; set; }
    
    /// <summary>
    /// Cohort identifier (e.g., "2025-10" for October 2025)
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
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// When the entity was created
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
