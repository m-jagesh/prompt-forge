using PromptVault.Domain.ValueObjects;

namespace PromptVault.Domain.Exceptions;

/// <summary>
/// Exception thrown when an attempt is made to vote more than once with the same session.
/// </summary>
public sealed class DuplicateVoteException : DomainException
{
    /// <summary>
    /// Gets the ID of the prompt being voted on.
    /// </summary>
    public PromptId PromptId { get; }

    /// <summary>
    /// Gets the session ID that attempted the duplicate vote.
    /// </summary>
    public Guid SessionId { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="DuplicateVoteException"/> class.
    /// </summary>
    /// <param name="promptId">The ID of the prompt</param>
    /// <param name="sessionId">The session ID</param>
    public DuplicateVoteException(PromptId promptId, Guid sessionId)
        : base($"Session '{sessionId}' has already voted on prompt '{promptId}'.")
    {
        PromptId = promptId;
        SessionId = sessionId;
    }
}

/// <summary>
/// Exception thrown when an attempt is made to edit a prompt without proper authorization.
/// </summary>
public sealed class PromptEditNotAllowedException : DomainException
{
    /// <summary>
    /// Gets the ID of the prompt that cannot be edited.
    /// </summary>
    public PromptId PromptId { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="PromptEditNotAllowedException"/> class.
    /// </summary>
    /// <param name="promptId">The ID of the prompt</param>
    /// <param name="message">Optional custom message</param>
    public PromptEditNotAllowedException(PromptId promptId, string? message = null)
        : base(message ?? $"Prompt '{promptId}' cannot be edited. Only the author can edit this prompt.")
    {
        PromptId = promptId;
    }
}

/// <summary>
/// Exception thrown when an attempt is made to add a reply beyond the maximum comment depth.
/// </summary>
public sealed class MaxCommentDepthExceededException : DomainException
{
    /// <summary>
    /// Gets the ID of the comment.
    /// </summary>
    public CommentId CommentId { get; }

    /// <summary>
    /// Gets the maximum allowed depth.
    /// </summary>
    public int MaxDepth { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="MaxCommentDepthExceededException"/> class.
    /// </summary>
    /// <param name="commentId">The ID of the comment</param>
    /// <param name="maxDepth">The maximum allowed depth (default 3)</param>
    public MaxCommentDepthExceededException(CommentId commentId, int maxDepth = 3)
        : base($"Cannot add reply to comment '{commentId}'. Maximum comment depth of {maxDepth} has been reached.")
    {
        CommentId = commentId;
        MaxDepth = maxDepth;
    }
}

/// <summary>
/// Exception thrown when an invalid vote type is provided.
/// </summary>
public sealed class InvalidVoteTypeException : DomainException
{
    /// <summary>
    /// Gets the invalid vote type that was provided.
    /// </summary>
    public string VoteType { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="InvalidVoteTypeException"/> class.
    /// </summary>
    /// <param name="voteType">The invalid vote type</param>
    public InvalidVoteTypeException(string voteType)
        : base($"Invalid vote type '{voteType}'. Valid types are 'upvote' and 'downvote'.")
    {
        VoteType = voteType;
    }
}
