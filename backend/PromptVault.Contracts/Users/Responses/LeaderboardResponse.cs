namespace PromptVault.Contracts.Users.Responses;

/// <summary>
/// Leaderboard entry response.
/// FEATURE_026: Reputation tiers and leaderboard.
/// </summary>
public class LeaderboardEntryResponse
{
    public int Rank { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
    public string? AvatarUrl { get; set; }
    public int ReputationScore { get; set; }
    public string ReputationTier { get; set; } = string.Empty;
    public string TierIcon { get; set; } = string.Empty;
    public int PromptsCreated { get; set; }
    public int CommentsPosted { get; set; }
    public int TotalUpvotes { get; set; }
    public int BadgeCount { get; set; }
}

/// <summary>
/// Leaderboard response with pagination.
/// </summary>
public class LeaderboardResponse
{
    public List<LeaderboardEntryResponse> Leaders { get; set; } = new();
    public LeaderboardEntryResponse? CurrentUser { get; set; }
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public bool HasMore { get; set; }
}

/// <summary>
/// Reputation tier information response.
/// </summary>
public class ReputationTierInfoResponse
{
    public string Name { get; set; } = string.Empty;
    public string IconName { get; set; } = string.Empty;
    public string ColorClass { get; set; } = string.Empty;
    public int MinScore { get; set; }
    public int? MaxScore { get; set; }
    public int UserCount { get; set; }
}

/// <summary>
/// Response for all reputation tiers with statistics.
/// </summary>
public class ReputationTiersResponse
{
    public List<ReputationTierInfoResponse> Tiers { get; set; } = new();
    public int TotalUsers { get; set; }
}
