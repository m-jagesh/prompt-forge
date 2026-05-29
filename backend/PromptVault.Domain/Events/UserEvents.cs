using PromptVault.Domain.Common;

namespace PromptVault.Domain.Events;

/// <summary>
/// Base record for all user-related domain events.
/// </summary>
public abstract record UserDomainEvent : DomainEvent
{
    /// <summary>
    /// Gets the ID of the user that raised the event.
    /// </summary>
    public string UserId { get; }

    protected UserDomainEvent(string userId)
    {
        UserId = userId ?? throw new ArgumentNullException(nameof(userId));
    }
}

/// <summary>
/// Raised when a new user registers in the system.
/// </summary>
public sealed record UserRegisteredEvent : UserDomainEvent
{
    /// <summary>
    /// Gets the user's email address.
    /// </summary>
    public string Email { get; }

    /// <summary>
    /// Gets the user's display name.
    /// </summary>
    public string? DisplayName { get; }

    /// <summary>
    /// Gets when the account was created.
    /// </summary>
    public DateTime RegisteredAt { get; }

    public UserRegisteredEvent(
        string userId,
        string email,
        string? displayName,
        DateTime registeredAt)
        : base(userId)
    {
        Email = email ?? throw new ArgumentNullException(nameof(email));
        DisplayName = displayName;
        RegisteredAt = registeredAt;
    }
}

/// <summary>
/// Raised when a user requests a password reset.
/// </summary>
public sealed record PasswordResetRequestedEvent : UserDomainEvent
{
    /// <summary>
    /// Gets the user's email address.
    /// </summary>
    public string Email { get; }

    /// <summary>
    /// Gets the password reset token.
    /// </summary>
    public string ResetToken { get; }

    /// <summary>
    /// Gets when the reset token expires.
    /// </summary>
    public DateTime ExpiresAt { get; }

    /// <summary>
    /// Gets when the reset was requested.
    /// </summary>
    public DateTime RequestedAt { get; }

    public PasswordResetRequestedEvent(
        string userId,
        string email,
        string resetToken,
        DateTime expiresAt,
        DateTime requestedAt)
        : base(userId)
    {
        Email = email ?? throw new ArgumentNullException(nameof(email));
        ResetToken = resetToken ?? throw new ArgumentNullException(nameof(resetToken));
        ExpiresAt = expiresAt;
        RequestedAt = requestedAt;
    }
}

/// <summary>
/// Raised when a user is mentioned in a comment (@username).
/// FEATURE_026: User mentions notification.
/// </summary>
public sealed record UserMentionedEvent : UserDomainEvent
{
    /// <summary>
    /// Gets the ID of the comment where the mention occurred.
    /// </summary>
    public Guid CommentId { get; }

    /// <summary>
    /// Gets the ID of the prompt the comment belongs to.
    /// </summary>
    public Guid PromptId { get; }

    /// <summary>
    /// Gets the ID of the user who mentioned (author of the comment).
    /// </summary>
    public string MentionedByUserId { get; }

    /// <summary>
    /// Gets the display name of the user who mentioned.
    /// </summary>
    public string MentionedByUsername { get; }

    /// <summary>
    /// Gets when the mention occurred.
    /// </summary>
    public DateTime MentionedAt { get; }

    public UserMentionedEvent(
        string userId,
        Guid commentId,
        Guid promptId,
        string mentionedByUserId,
        string mentionedByUsername,
        DateTime mentionedAt)
        : base(userId)
    {
        CommentId = commentId;
        PromptId = promptId;
        MentionedByUserId = mentionedByUserId ?? throw new ArgumentNullException(nameof(mentionedByUserId));
        MentionedByUsername = mentionedByUsername ?? throw new ArgumentNullException(nameof(mentionedByUsername));
        MentionedAt = mentionedAt;
    }
}
