namespace PromptVault.Contracts.Insights.Responses;

/// <summary>
/// Response model for user engagement score
/// </summary>
public class EngagementScoreResponse
{
    /// <summary>
    /// User ID
    /// </summary>
    public required string UserId { get; set; }
    
    /// <summary>
    /// Calculated engagement score (0-100)
    /// </summary>
    public decimal EngagementScore { get; set; }
    
    /// <summary>
    /// Activity level classification
    /// </summary>
    public string ActivityLevel { get; set; } = string.Empty;
    
    /// <summary>
    /// Total prompts created by user
    /// </summary>
    public int PromptsCount { get; set; }
    
    /// <summary>
    /// Total comments made by user
    /// </summary>
    public int CommentsCount { get; set; }
    
    /// <summary>
    /// Total votes given by user
    /// </summary>
    public int VotesGivenCount { get; set; }
    
    /// <summary>
    /// Total bookmarks created by user
    /// </summary>
    public int BookmarksCount { get; set; }
    
    /// <summary>
    /// Total number of days user has been active
    /// </summary>
    public int DaysActive { get; set; }
    
    /// <summary>
    /// Current consecutive days streak
    /// </summary>
    public int CurrentStreak { get; set; }
    
    /// <summary>
    /// Last date user was active
    /// </summary>
    public DateTime? LastActivityDate { get; set; }
    
    /// <summary>
    /// When the score was calculated
    /// </summary>
    public DateTime CalculatedAt { get; set; }
    
    /// <summary>
    /// User's email (optional, for admin view)
    /// </summary>
    public string? UserEmail { get; set; }
    
    /// <summary>
    /// User's display name (optional)
    /// </summary>
    public string? UserName { get; set; }
}
