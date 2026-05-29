namespace PromptVault.Domain.ValueObjects;

/// <summary>
/// Types of reactions users can give to comments (beyond simple upvote/downvote).
/// </summary>
public enum ReactionType
{
    /// <summary>
    /// General positive reaction
    /// </summary>
    Like = 1,

    /// <summary>
    /// Comment was helpful or useful
    /// </summary>
    Helpful = 2,

    /// <summary>
    /// Comment provided valuable insight
    /// </summary>
    Insightful = 3,

    /// <summary>
    /// Comment was funny
    /// </summary>
    Funny = 4,

    /// <summary>
    /// Celebrate or congratulate
    /// </summary>
    Celebrate = 5
}
