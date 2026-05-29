namespace PromptVault.Core.Constants;

/// <summary>
/// Defines the types of email notifications that can be sent to users.
/// </summary>
public enum NotificationType
{
    /// <summary>
    /// Comment notifications (when someone comments on your content).
    /// </summary>
    Comment = 0,

    /// <summary>
    /// Vote notifications (milestone upvotes reached).
    /// </summary>
    Vote = 1,

    /// <summary>
    /// Moderation decision notifications (content hidden/unhidden).
    /// Critical notification - cannot be disabled.
    /// </summary>
    Moderation = 2,

    /// <summary>
    /// Weekly digest emails (batched activity summary).
    /// </summary>
    Digest = 3,

    /// <summary>
    /// System announcements (maintenance, new features).
    /// </summary>
    System = 4,

    /// <summary>
    /// Password reset emails.
    /// Critical notification - cannot be disabled.
    /// </summary>
    PasswordReset = 5
}
