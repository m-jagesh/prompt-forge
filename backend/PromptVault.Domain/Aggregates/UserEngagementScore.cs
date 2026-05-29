namespace PromptVault.Domain.Aggregates;

/// <summary>
/// Represents user engagement metrics and activity scoring
/// </summary>
public class UserEngagementScore
{
    /// <summary>
    /// Primary key
    /// </summary>
    public Guid Id { get; set; }
    
    /// <summary>
    /// User ID (foreign key to AspNetUsers)
    /// </summary>
    public required string UserId { get; set; }
    
    /// <summary>
    /// Calculated engagement score (0-100)
    /// </summary>
    public decimal EngagementScore { get; set; }
    
    /// <summary>
    /// Activity level classification
    /// </summary>
    public ActivityLevel ActivityLevel { get; set; } = ActivityLevel.Low;
    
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
    public DateTime CalculatedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// When the entity was created
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// When the entity was last updated
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// User activity level classification
/// </summary>
public enum ActivityLevel
{
    Low,
    Medium,
    High,
    PowerUser
}
