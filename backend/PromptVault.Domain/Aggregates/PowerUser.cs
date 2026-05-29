namespace PromptVault.Domain.Aggregates;

/// <summary>
/// Represents a recognized power user with contribution metrics
/// </summary>
public class PowerUser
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
    /// Power user tier classification
    /// </summary>
    public PowerUserTier Tier { get; set; } = PowerUserTier.Bronze;
    
    /// <summary>
    /// Total contribution score
    /// </summary>
    public int ContributionScore { get; set; }
    
    /// <summary>
    /// Total prompts created
    /// </summary>
    public int PromptsCreated { get; set; }
    
    /// <summary>
    /// Total votes received on user's prompts
    /// </summary>
    public int VotesReceived { get; set; }
    
    /// <summary>
    /// Total comments made
    /// </summary>
    public int CommentsMade { get; set; }
    
    /// <summary>
    /// Recognition badges (JSON array)
    /// </summary>
    public string? Badges { get; set; }
    
    /// <summary>
    /// Achievements earned (JSON array)
    /// </summary>
    public string? Achievements { get; set; }
    
    /// <summary>
    /// When the user was recognized as power user
    /// </summary>
    public DateTime RecognizedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// When the power user data was last updated
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// When the entity was created
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// Power user tier classification
/// </summary>
public enum PowerUserTier
{
    Bronze,
    Silver,
    Gold,
    Platinum
}
