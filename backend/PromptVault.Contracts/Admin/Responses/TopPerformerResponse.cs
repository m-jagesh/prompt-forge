namespace PromptVault.Contracts.Admin;

/// <summary>
/// Top performing moderator details
/// </summary>
public class TopPerformerResponse
{
    /// <summary>
    /// Unique identifier of the top performing moderator
    /// </summary>
    public required string UserId { get; set; }

    /// <summary>
    /// Display name of the top performing moderator
    /// </summary>
    public required string UserName { get; set; }

    /// <summary>
    /// Number of flags reviewed by the top performer in the last 30 days
    /// </summary>
    public int FlagsReviewed { get; set; }
}
