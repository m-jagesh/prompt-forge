namespace PromptVault.Contracts.Insights.Responses;

/// <summary>
/// Single row in retention matrix
/// </summary>
public class CohortRetentionRow
{
    /// <summary>
    /// Cohort identifier
    /// </summary>
    public string CohortIdentifier { get; set; } = string.Empty;
    
    /// <summary>
    /// Cohort start date
    /// </summary>
    public DateTime CohortStartDate { get; set; }
    
    /// <summary>
    /// Total users in cohort
    /// </summary>
    public int TotalUsers { get; set; }
    
    /// <summary>
    /// Retention percentages at different time periods
    /// </summary>
    public decimal? Day1 { get; set; }
    public decimal? Week1 { get; set; }
    public decimal? Month1 { get; set; }
    public decimal? Month3 { get; set; }
    public decimal? Month6 { get; set; }
}

/// <summary>
/// Response with cohort retention matrix for heatmap
/// </summary>
public class RetentionMatrixResponse
{
    /// <summary>
    /// List of cohorts with retention data
    /// </summary>
    public List<CohortRetentionRow> Cohorts { get; set; } = new();
}
