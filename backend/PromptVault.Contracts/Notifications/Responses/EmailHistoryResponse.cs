namespace PromptVault.Contracts.Notifications;

/// <summary>
/// Response DTO for email history records.
/// </summary>
public record EmailHistoryResponse
{
    /// <summary>
    /// Gets or initializes the email queue record ID.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// Gets or initializes the recipient user ID.
    /// </summary>
    public string? UserId { get; init; }

    /// <summary>
    /// Gets or initializes the recipient email address.
    /// </summary>
    public required string RecipientEmail { get; init; }

    /// <summary>
    /// Gets or initializes the email subject.
    /// </summary>
    public required string Subject { get; init; }

    /// <summary>
    /// Gets or initializes the email type (e.g., "CommentNotification", "WelcomeEmail").
    /// </summary>
    public required string EmailType { get; init; }

    /// <summary>
    /// Gets or initializes the email status (Pending, Sent, Failed).
    /// </summary>
    public required string Status { get; init; }

    /// <summary>
    /// Gets or initializes the email priority (Low, Normal, High, Critical).
    /// </summary>
    public required string Priority { get; init; }

    /// <summary>
    /// Gets or initializes the number of send attempts.
    /// </summary>
    public int Attempts { get; init; }

    /// <summary>
    /// Gets or initializes the error message if send failed.
    /// </summary>
    public string? ErrorMessage { get; init; }

    /// <summary>
    /// Gets or initializes when the email was queued.
    /// </summary>
    public DateTime QueuedAt { get; init; }

    /// <summary>
    /// Gets or initializes when the email was sent (null if not sent).
    /// </summary>
    public DateTime? SentAt { get; init; }

    /// <summary>
    /// Gets or initializes when the next retry is scheduled (null if not applicable).
    /// </summary>
    public DateTime? NextRetryAt { get; init; }
}
