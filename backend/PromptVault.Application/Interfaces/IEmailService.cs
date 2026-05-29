namespace PromptVault.Application.Interfaces;

/// <summary>
/// Service for sending emails via SMTP.
/// Provides both immediate and queued email delivery methods.
/// NOTE: EmailMessage DTO is defined in PromptVault.Application.DTOs.
/// </summary>
public interface IEmailService
{
    /// <summary>
    /// Sends an email immediately via SMTP (synchronous).
    /// Used by background worker to process queued emails.
    /// </summary>
    /// <param name="message">The email message to send.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if email was sent successfully, false otherwise.</returns>
    Task<bool> SendEmailAsync(object message, CancellationToken cancellationToken = default);

    /// <summary>
    /// Queues an email for asynchronous delivery by background worker.
    /// </summary>
    /// <param name="message">The email message to queue.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task QueueEmailAsync(object message, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends an email using a Razor template.
    /// </summary>
    /// <param name="templateName">Name of the Razor template (e.g., "Welcome").</param>
    /// <param name="model">The model object to bind to the template.</param>
    /// <param name="recipient">Email address of the recipient.</param>
    /// <param name="subject">Email subject line.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task SendTemplatedEmailAsync(
        string templateName,
        object model,
        string recipient,
        string subject,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a test email to verify email configuration.
    /// </summary>
    /// <param name="recipient">Email address to send test email to.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task SendTestEmailAsync(string recipient, CancellationToken cancellationToken = default);
}
