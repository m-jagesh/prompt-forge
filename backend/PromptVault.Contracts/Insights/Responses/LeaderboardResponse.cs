namespace PromptVault.Contracts.Insights.Responses;

/// <summary>
/// Leaderboard entry for public display
/// </summary>
public class LeaderboardEntry
{
    /// <summary>
    /// Rank position (1-based)
    /// </summary>
    public int Rank { get; set; }
    
    /// <summary>
    /// User display name
    /// </summary>
    public string UserName { get; set; } = string.Empty;
    
    /// <summary>
    /// Power user tier
    /// </summary>
    public string Tier { get; set; } = string.Empty;
    
    /// <summary>
    /// Contribution score
    /// </summary>
    public int ContributionScore { get; set; }
    
    /// <summary>
    /// Total prompts created
    /// </summary>
    public int PromptsCreated { get; set; }
    
    /// <summary>
    /// Total votes received
    /// </summary>
    public int VotesReceived { get; set; }
    
    /// <summary>
    /// Badges earned
    /// </summary>
    public List<string> Badges { get; set; } = new();
}

/// <summary>
/// Leaderboard response
/// </summary>
public class LeaderboardResponse
{
    /// <summary>
    /// List of top contributors
    /// </summary>
    public List<LeaderboardEntry> Entries { get; set; } = new();
    
    /// <summary>
    /// Total power users in system
    /// </summary>
    public int TotalPowerUsers { get; set; }
    
    /// <summary>
    /// When the leaderboard was generated
    /// </summary>
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
}
