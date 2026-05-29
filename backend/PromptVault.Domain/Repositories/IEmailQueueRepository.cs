using PromptVault.Domain.Entities;

namespace PromptVault.Domain.Repositories;

/// <summary>
/// Repository interface for managing queued emails.
/// </summary>
public interface IEmailQueueRepository
{
    /// <summary>
    /// Adds a new email to the queue.
    /// </summary>
    Task AddAsync(EmailQueue email, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets pending emails ready to be sent, ordered by priority and created date.
    /// </summary>
    /// <param name="batchSize">Maximum number of emails to retrieve.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>List of pending emails.</returns>
    Task<List<EmailQueue>> GetPendingEmailsAsync(int batchSize = 10, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets an email by its ID.
    /// </summary>
    Task<EmailQueue?> GetByIdAsync(string id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing email in the queue.
    /// </summary>
    void Update(EmailQueue email);

    /// <summary>
    /// Gets the count of pending emails in the queue.
    /// </summary>
    Task<int> GetPendingCountAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the count of emails sent today for a specific recipient (for rate limiting).
    /// </summary>
    Task<int> GetTodayCountForRecipientAsync(string recipientEmail, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if a duplicate email exists (same recipient, template, and recent timestamp).
    /// </summary>
    Task<bool> IsDuplicateAsync(
        string recipientEmail,
        string? templateName,
        int withinMinutes = 10,
        CancellationToken cancellationToken = default);
}
