using PromptVault.Contracts.Notifications;

namespace PromptVault.Application.Interfaces;

/// <summary>
/// Service for querying email history and statistics (admin operations).
/// </summary>
public interface IEmailHistoryService
{
    /// <summary>
    /// Get paginated email history with optional filtering.
    /// </summary>
    /// <param name="status">Filter by status (Pending, Sent, Failed)</param>
    /// <param name="emailType">Filter by email type (e.g., "CommentNotification")</param>
    /// <param name="userId">Filter by recipient user ID</param>
    /// <param name="fromDate">Filter emails queued after this date</param>
    /// <param name="toDate">Filter emails queued before this date</param>
    /// <param name="skip">Number of records to skip (for pagination)</param>
    /// <param name="take">Number of records to take (max 100)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of email history records with total count</returns>
    Task<(List<EmailHistoryResponse> items, int totalCount)> GetEmailHistoryAsync(
        string? status = null,
        string? emailType = null,
        string? userId = null,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        int skip = 0,
        int take = 50,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get email delivery statistics for a date range.
    /// </summary>
    /// <param name="fromDate">Start of date range (null = all time)</param>
    /// <param name="toDate">End of date range (null = now)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Email statistics</returns>
    Task<EmailStatsResponse> GetEmailStatsAsync(
        DateTime? fromDate = null,
        DateTime? toDate = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get current email queue status.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Queue status information</returns>
    Task<EmailQueueStatusResponse> GetQueueStatusAsync(
        CancellationToken cancellationToken = default);
}
