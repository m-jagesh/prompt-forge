namespace PromptVault.Contracts.Admin.Responses;

/// <summary>
/// Admin dashboard statistics response
/// </summary>
public class AdminDashboardStatsResponse
{
    /// <summary>
    /// Total number of users in the system
    /// </summary>
    public int TotalUsers { get; set; }

    /// <summary>
    /// Number of active (non-suspended) users
    /// </summary>
    public int ActiveUsers { get; set; }

    /// <summary>
    /// Number of suspended users
    /// </summary>
    public int SuspendedUsers { get; set; }

    /// <summary>
    /// Total number of prompts
    /// </summary>
    public int TotalPrompts { get; set; }

    /// <summary>
    /// Number of public (non-hidden) prompts
    /// </summary>
    public int PublicPrompts { get; set; }

    /// <summary>
    /// Number of hidden prompts
    /// </summary>
    public int HiddenPrompts { get; set; }

    /// <summary>
    /// Total number of comments
    /// </summary>
    public int TotalComments { get; set; }

    /// <summary>
    /// Number of pending moderation flags
    /// </summary>
    public int PendingFlags { get; set; }

    /// <summary>
    /// Number of resolved moderation flags
    /// </summary>
    public int ResolvedFlags { get; set; }

    /// <summary>
    /// Total number of moderation flags (pending + resolved)
    /// </summary>
    public int TotalFlags { get; set; }

    /// <summary>
    /// Number of new users registered today
    /// </summary>
    public int NewUsersToday { get; set; }

    /// <summary>
    /// Number of new prompts created today
    /// </summary>
    public int NewPromptsToday { get; set; }
}
