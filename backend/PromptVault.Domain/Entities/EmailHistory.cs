using PromptVault.Domain.Common;

namespace PromptVault.Domain.Entities;

/// <summary>
/// Entity representing an audit record of a sent email.
/// Used for tracking, reporting, and bounce detection.
/// </summary>
public class EmailHistory : Entity<string>
{
    /// <summary>
    /// Gets or sets the user ID of the recipient (null for anonymous recipients).
    /// </summary>
    public string? RecipientUserId { get; set; }

    /// <summary>
    /// Gets or sets the email address of the recipient.
    /// </summary>
    public string RecipientEmail { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the email subject line.
    /// </summary>
    public string Subject { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the name of the Razor template used.
    /// </summary>
    public string? TemplateName { get; set; }

    /// <summary>
    /// Gets or sets the final status of the email delivery.
    /// Values: Sent, Failed, Bounced.
    /// </summary>
    public EmailHistoryStatus Status { get; set; }

    /// <summary>
    /// Gets or sets the SMTP error message if failed.
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// Gets or sets the SMTP response code.
    /// 250 = success, 4xx = temporary failure, 5xx = permanent failure.
    /// </summary>
    public int? SmtpResponseCode { get; set; }

    /// <summary>
    /// Gets or sets the type of entity this email relates to (Prompt, Comment, User, etc.).
    /// </summary>
    public string? RelatedEntityType { get; set; }

    /// <summary>
    /// Gets or sets the ID of the related entity.
    /// </summary>
    public string? RelatedEntityId { get; set; }

    /// <summary>
    /// Gets or sets when the email was sent or failed.
    /// </summary>
    public DateTime SentAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Gets or sets when the email was delivered (if tracking enabled).
    /// </summary>
    public DateTime? DeliveredAt { get; set; }

    /// <summary>
    /// Gets or sets when the email bounced (if tracking enabled).
    /// </summary>
    public DateTime? BouncedAt { get; set; }

    /// <summary>
    /// Creates a successful email history record.
    /// </summary>
    public static EmailHistory CreateSuccess(
        string recipientEmail,
        string subject,
        string? templateName,
        string? recipientUserId = null,
        string? relatedEntityType = null,
        string? relatedEntityId = null)
    {
        return new EmailHistory
        {
            Id = Guid.NewGuid().ToString(),
            RecipientEmail = recipientEmail,
            RecipientUserId = recipientUserId,
            Subject = subject,
            TemplateName = templateName,
            Status = EmailHistoryStatus.Sent,
            SmtpResponseCode = 250,
            RelatedEntityType = relatedEntityType,
            RelatedEntityId = relatedEntityId,
            SentAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Creates a failed email history record.
    /// </summary>
    public static EmailHistory CreateFailure(
        string recipientEmail,
        string subject,
        string? templateName,
        string errorMessage,
        int? smtpResponseCode = null,
        string? recipientUserId = null,
        string? relatedEntityType = null,
        string? relatedEntityId = null)
    {
        return new EmailHistory
        {
            Id = Guid.NewGuid().ToString(),
            RecipientEmail = recipientEmail,
            RecipientUserId = recipientUserId,
            Subject = subject,
            TemplateName = templateName,
            Status = EmailHistoryStatus.Failed,
            ErrorMessage = errorMessage,
            SmtpResponseCode = smtpResponseCode,
            RelatedEntityType = relatedEntityType,
            RelatedEntityId = relatedEntityId,
            SentAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Creates a bounced email history record.
    /// </summary>
    public static EmailHistory CreateBounce(
        string recipientEmail,
        string subject,
        string? templateName,
        string errorMessage,
        int smtpResponseCode = 550,
        string? recipientUserId = null)
    {
        return new EmailHistory
        {
            Id = Guid.NewGuid().ToString(),
            RecipientEmail = recipientEmail,
            RecipientUserId = recipientUserId,
            Subject = subject,
            TemplateName = templateName,
            Status = EmailHistoryStatus.Bounced,
            ErrorMessage = errorMessage,
            SmtpResponseCode = smtpResponseCode,
            SentAt = DateTime.UtcNow,
            BouncedAt = DateTime.UtcNow
        };
    }
}

/// <summary>
/// Status of an email in the history.
/// </summary>
public enum EmailHistoryStatus
{
    /// <summary>
    /// Email was successfully sent.
    /// </summary>
    Sent = 0,

    /// <summary>
    /// Email failed to send.
    /// </summary>
    Failed = 1,

    /// <summary>
    /// Email bounced (hard bounce - mailbox not found).
    /// </summary>
    Bounced = 2
}
