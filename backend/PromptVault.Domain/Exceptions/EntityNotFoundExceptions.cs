using PromptVault.Domain.ValueObjects;

namespace PromptVault.Domain.Exceptions;

/// <summary>
/// Exception thrown when a Prompt aggregate is not found.
/// </summary>
public sealed class PromptNotFoundException : DomainException
{
    /// <summary>
    /// Gets the ID of the prompt that was not found.
    /// </summary>
    public PromptId PromptId { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="PromptNotFoundException"/> class.
    /// </summary>
    /// <param name="promptId">The ID of the prompt that was not found</param>
    public PromptNotFoundException(PromptId promptId)
        : base($"Prompt with ID '{promptId}' was not found.")
    {
        PromptId = promptId;
    }
}

/// <summary>
/// Exception thrown when a Comment aggregate is not found.
/// </summary>
public sealed class CommentNotFoundException : DomainException
{
    /// <summary>
    /// Gets the ID of the comment that was not found.
    /// </summary>
    public CommentId CommentId { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="CommentNotFoundException"/> class.
    /// </summary>
    /// <param name="commentId">The ID of the comment that was not found</param>
    public CommentNotFoundException(CommentId commentId)
        : base($"Comment with ID '{commentId}' was not found.")
    {
        CommentId = commentId;
    }
}
