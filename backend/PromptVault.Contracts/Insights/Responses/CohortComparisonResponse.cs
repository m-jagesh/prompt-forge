namespace PromptVault.Contracts.Insights.Responses;

/// <summary>
/// Retention difference between cohorts
/// </summary>
public class RetentionDifference
{
    public decimal? Day1Diff { get; set; }
    public decimal? Week1Diff { get; set; }
    public decimal? Month1Diff { get; set; }
    public decimal? Month3Diff { get; set; }
    public decimal? Month6Diff { get; set; }
}

/// <summary>
/// Response comparing two cohorts
/// </summary>
public class CohortComparisonResponse
{
    /// <summary>
    /// First cohort data
    /// </summary>
    public CohortRetentionRow Cohort1 { get; set; } = null!;
    
    /// <summary>
    /// Second cohort data
    /// </summary>
    public CohortRetentionRow Cohort2 { get; set; } = null!;
    
    /// <summary>
    /// Difference in retention metrics (Cohort2 - Cohort1)
    /// </summary>
    public RetentionDifference Difference { get; set; } = null!;
}
