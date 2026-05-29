using PromptVault.Domain.Entities;

namespace PromptVault.Domain.Repositories;

/// <summary>
/// Repository interface for managing email history records.
/// </summary>
public interface IEmailHistoryRepository
{
    /// <summary>
    /// Adds a new email history record.
    /// </summary>
    Task AddAsync(EmailHistory history, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets email history for a specific user, ordered by sent date (newest first).
    /// </summary>
    Task<List<EmailHistory>> GetByUserIdAsync(
        string userId,
        int skip = 0,
        int take = 50,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets email history by status within a date range.
    /// </summary>
    Task<List<EmailHistory>> GetByStatusAsync(
        EmailHistoryStatus status,
        DateTime from,
        DateTime to,
        int skip = 0,
        int take = 100,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets email delivery statistics for a date range.
    /// </summary>
    Task<EmailStatsResult> GetStatsAsync(
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the number of bounces for a specific email address.
    /// </summary>
    Task<int> GetBounceCountAsync(string recipientEmail, CancellationToken cancellationToken = default);
}

/// <summary>
/// Email delivery statistics result.
/// </summary>
public record EmailStatsResult
{
    public int TotalSent { get; init; }
    public int TotalFailed { get; init; }
    public int TotalBounced { get; init; }
    public double FailureRate { get; init; }
    public double BounceRate { get; init; }
}
