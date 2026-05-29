namespace PromptVault.Contracts.Insights.Responses;

/// <summary>
/// Response model for power user
/// </summary>
public class PowerUserResponse
{
    /// <summary>
    /// User ID
    /// </summary>
    public required string UserId { get; set; }
    
    /// <summary>
    /// Power user tier
    /// </summary>
    public string Tier { get; set; } = string.Empty;
    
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
    /// Recognition badges
    /// </summary>
    public List<string> Badges { get; set; } = new();
    
    /// <summary>
    /// Achievements earned
    /// </summary>
    public List<string> Achievements { get; set; } = new();
    
    /// <summary>
    /// When the user was recognized as power user
    /// </summary>
    public DateTime RecognizedAt { get; set; }
    
    /// <summary>
    /// When the power user data was last updated
    /// </summary>
    public DateTime UpdatedAt { get; set; }
    
    /// <summary>
    /// User's email (optional, for admin view)
    /// </summary>
    public string? UserEmail { get; set; }
    
    /// <summary>
    /// User's display name (optional)
    /// </summary>
    public string? UserName { get; set; }
    
    /// <summary>
    /// Rank in leaderboard (optional)
    /// </summary>
    public int? Rank { get; set; }
}
