namespace PromptVault.Application.Commands;

/// <summary>
/// Command for upvoting a prompt.
/// </summary>
public sealed class UpvotePromptCommand
{
    /// <summary>
    /// The ID of the prompt to upvote.
    /// </summary>
    public required Guid PromptId { get; init; }

    /// <summary>
    /// Session ID of the voter.
    /// </summary>
    public required string VoterSessionId { get; init; }
}

/// <summary>
/// Command for downvoting a prompt.
/// </summary>
public sealed class DownvotePromptCommand
{
    /// <summary>
    /// The ID of the prompt to downvote.
    /// </summary>
    public required Guid PromptId { get; init; }

    /// <summary>
    /// Session ID of the voter.
    /// </summary>
    public required string VoterSessionId { get; init; }
}

/// <summary>
/// Command for changing a vote on a prompt.
/// </summary>
public sealed class ChangeVoteCommand
{
    /// <summary>
    /// The ID of the prompt.
    /// </summary>
    public required Guid PromptId { get; init; }

    /// <summary>
    /// Session ID of the voter.
    /// </summary>
    public required string VoterSessionId { get; init; }

    /// <summary>
    /// The previous vote type ("upvote" or "downvote").
    /// </summary>
    public required string PreviousVoteType { get; init; }

    /// <summary>
    /// The new vote type ("upvote" or "downvote").
    /// </summary>
    public required string NewVoteType { get; init; }
}
