namespace PromptVault.Contracts.Common.Responses;

/// <summary>
/// Profile statistics response
/// </summary>
public class ProfileStatsResponse
{
    /// <summary>
    /// Username for the user
    /// </summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// Total number of prompts created by the user
    /// </summary>
    public int PromptsCreated { get; set; }

    /// <summary>
    /// Total number of bookmarks saved by the user
    /// </summary>
    public int BookmarkCount { get; set; }

    /// <summary>
    /// Total views across all user's prompts
    /// </summary>
    public int TotalViews { get; set; }

    /// <summary>
    /// Total upvotes across all user's prompts
    /// </summary>
    public int TotalUpvotes { get; set; }

    /// <summary>
    /// Total downvotes across all user's prompts
    /// </summary>
    public int TotalDownvotes { get; set; }

    /// <summary>
    /// Average rating across all user's prompts
    /// </summary>
    public decimal? AverageRating { get; set; }

    /// <summary>
    /// User's display name
    /// </summary>
    public string? DisplayName { get; set; }

    /// <summary>
    /// User's email
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Timestamp when the user's email was verified
    /// </summary>
    public DateTime? EmailVerifiedAt { get; set; }

    /// <summary>
    /// Timestamp of user's last login
    /// </summary>
    public DateTime? LastLoginAt { get; set; }
}
