using PromptVault.Domain.Common;

namespace PromptVault.Domain.Entities;

/// <summary>
/// Entity representing a queued email awaiting delivery.
/// Used by background worker to process emails asynchronously.
/// </summary>
public class EmailQueue : Entity<string>
{
    /// <summary>
    /// Parameterless constructor for EF Core.
    /// </summary>
    protected EmailQueue() : base()
    {
    }

    /// <summary>
    /// Constructor with ID for creating new email queue entries.
    /// </summary>
    /// <param name="id">The unique identifier (GUID string)</param>
    public EmailQueue(string id) : base(id)
    {
    }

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
    /// Gets or sets the HTML body of the email.
    /// </summary>
    public string BodyHtml { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the plain text body of the email (fallback).
    /// </summary>
    public string? BodyText { get; set; }

    /// <summary>
    /// Gets or sets the name of the Razor template used to generate this email.
    /// </summary>
    public string? TemplateName { get; set; }

    /// <summary>
    /// Gets or sets the serialized JSON data for template rendering.
    /// </summary>
    public string? TemplateData { get; set; }

    /// <summary>
    /// Gets or sets the priority of this email.
    /// 10 = High (moderation, password reset), 0 = Normal, -10 = Low (digests).
    /// </summary>
    public int Priority { get; set; } = 0;

    /// <summary>
    /// Gets or sets the current status of the email.
    /// Values: Pending, Sending, Sent, Failed.
    /// </summary>
    public EmailQueueStatus Status { get; set; } = EmailQueueStatus.Pending;

    /// <summary>
    /// Gets or sets the scheduled send time (null = send immediately).
    /// </summary>
    public DateTime? ScheduledFor { get; set; }

    /// <summary>
    /// Gets or sets the number of send attempts made.
    /// </summary>
    public int RetryCount { get; set; } = 0;

    /// <summary>
    /// Gets or sets the last SMTP error message received.
    /// </summary>
    public string? LastErrorMessage { get; set; }

    /// <summary>
    /// Gets or sets when this email was queued.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Gets or sets when this email was successfully sent or permanently failed.
    /// </summary>
    public DateTime? ProcessedAt { get; set; }

    /// <summary>
    /// Marks the email as being sent (picked up by worker).
    /// </summary>
    public void MarkAsSending()
    {
        Status = EmailQueueStatus.Sending;
        RetryCount++;
    }

    /// <summary>
    /// Marks the email as successfully sent.
    /// </summary>
    public void MarkAsSent()
    {
        Status = EmailQueueStatus.Sent;
        ProcessedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Marks the email as failed with an error message.
    /// </summary>
    public void MarkAsFailed(string errorMessage)
    {
        Status = EmailQueueStatus.Failed;
        LastErrorMessage = errorMessage;
        ProcessedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Requeues the email for retry with exponential backoff.
    /// </summary>
    public void RequeueForRetry()
    {
        Status = EmailQueueStatus.Pending;
        
        // Exponential backoff: 1 min, 5 min, 30 min
        var delayMinutes = RetryCount switch
        {
            1 => 1,
            2 => 5,
            _ => 30
        };

        ScheduledFor = DateTime.UtcNow.AddMinutes(delayMinutes);
    }

    /// <summary>
    /// Determines if this email can be retried based on retry count.
    /// </summary>
    public bool CanRetry() => RetryCount < 3;
}

/// <summary>
/// Status of an email in the queue.
/// </summary>
public enum EmailQueueStatus
{
    /// <summary>
    /// Email is waiting to be sent.
    /// </summary>
    Pending = 0,

    /// <summary>
    /// Email is currently being sent by a worker.
    /// </summary>
    Sending = 1,

    /// <summary>
    /// Email was successfully sent.
    /// </summary>
    Sent = 2,

    /// <summary>
    /// Email failed to send after all retry attempts.
    /// </summary>
    Failed = 3
}
