namespace PromptVault.Application.DTOs;

/// <summary>
/// Data transfer object representing an email message.
/// </summary>
public record EmailMessage
{
    /// <summary>
    /// Gets or initializes the recipient email address.
    /// </summary>
    public required string To { get; init; }

    /// <summary>
    /// Gets or initializes the email subject line.
    /// </summary>
    public required string Subject { get; init; }

    /// <summary>
    /// Gets or initializes the HTML body of the email.
    /// </summary>
    public required string BodyHtml { get; init; }

    /// <summary>
    /// Gets or initializes the plain text body of the email (fallback for non-HTML clients).
    /// </summary>
    public string? BodyText { get; init; }

    /// <summary>
    /// Gets or initializes the sender email address (optional, defaults to system default).
    /// </summary>
    public string? FromAddress { get; init; }

    /// <summary>
    /// Gets or initializes the sender display name (optional).
    /// </summary>
    public string? FromName { get; init; }

    /// <summary>
    /// Gets or initializes whether this email is high priority (moderation, password reset).
    /// High priority emails are processed first in the queue.
    /// </summary>
    public bool IsHighPriority { get; init; } = false;

    /// <summary>
    /// Gets or initializes the template name used to generate this email (for tracking).
    /// </summary>
    public string? TemplateName { get; init; }
}
