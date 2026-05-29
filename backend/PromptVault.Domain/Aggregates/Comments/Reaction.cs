using PromptVault.Domain.Common;
using PromptVault.Domain.ValueObjects;

namespace PromptVault.Domain.Aggregates.Comments;

/// <summary>
/// Represents a user reaction to a comment (like, helpful, insightful, etc.).
/// Part of the Comment aggregate but can be queried independently for analytics.
/// </summary>
public sealed class Reaction : Entity<Guid>
{
    private CommentId _commentId = null!;
    private ReactionType _reactionType;
    private string _reactorUserId = null!;
    private DateTime _createdAt;

    /// <summary>
    /// The comment this reaction belongs to.
    /// </summary>
    public CommentId CommentId => _commentId;

    /// <summary>
    /// The type of reaction (Like, Helpful, Insightful, etc.).
    /// </summary>
    public ReactionType ReactionType => _reactionType;

    /// <summary>
    /// User ID of the user who reacted (authenticated users only).
    /// </summary>
    public string ReactorUserId => _reactorUserId;

    /// <summary>
    /// When the reaction was created.
    /// </summary>
    public DateTime CreatedAt => _createdAt;

    // Navigation property (EF Core)
    public Comment Comment { get; private set; } = null!;

    // Private constructor for EF Core
    private Reaction() : base(Guid.NewGuid())
    {
    }

    private Reaction(
        Guid id,
        CommentId commentId,
        ReactionType reactionType,
        string reactorUserId
    ) : base(id)
    {
        if (string.IsNullOrWhiteSpace(reactorUserId))
            throw new ArgumentException("Reactor user ID is required", nameof(reactorUserId));

        _commentId = commentId ?? throw new ArgumentNullException(nameof(commentId));
        _reactionType = reactionType;
        _reactorUserId = reactorUserId;
        _createdAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Creates a new reaction to a comment.
    /// </summary>
    public static Reaction Create(
        CommentId commentId,
        ReactionType reactionType,
        string reactorUserId
    )
    {
        return new Reaction(
            Guid.NewGuid(),
            commentId,
            reactionType,
            reactorUserId
        );
    }

    /// <summary>
    /// Check if this reaction is from the same user.
    /// </summary>
    public bool IsFromSameReactor(string userId)
    {
        return _reactorUserId == userId;
    }
}
