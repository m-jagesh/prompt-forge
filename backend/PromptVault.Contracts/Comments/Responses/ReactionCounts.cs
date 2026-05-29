namespace PromptVault.Contracts.Comments.Responses;

/// <summary>
/// Reaction counts for a comment grouped by type
/// </summary>
public class ReactionCounts
{
    /// <summary>
    /// Number of Like reactions
    /// </summary>
    public int Like { get; set; }

    /// <summary>
    /// Number of Helpful reactions
    /// </summary>
    public int Helpful { get; set; }

    /// <summary>
    /// Number of Insightful reactions
    /// </summary>
    public int Insightful { get; set; }

    /// <summary>
    /// Number of Funny reactions
    /// </summary>
    public int Funny { get; set; }

    /// <summary>
    /// Number of Celebrate reactions
    /// </summary>
    public int Celebrate { get; set; }

    /// <summary>
    /// Total number of all reactions
    /// </summary>
    public int Total => Like + Helpful + Insightful + Funny + Celebrate;
}
