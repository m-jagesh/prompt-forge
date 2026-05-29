using Microsoft.EntityFrameworkCore;
using PromptVault.Domain.Entities;
using PromptVault.Domain.Repositories;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Infrastructure.Repositories;

/// <summary>
/// Repository for managing email history operations with EF Core.
/// </summary>
public class EmailHistoryRepository : IEmailHistoryRepository
{
    private readonly PromptVaultDbContext _context;

    public EmailHistoryRepository(PromptVaultDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Adds a new email history record.
    /// </summary>
    public async Task AddAsync(EmailHistory history, CancellationToken cancellationToken = default)
    {
        await _context.EmailHistory.AddAsync(history, cancellationToken);
    }

    /// <summary>
    /// Gets email history for a specific user, ordered by sent date (newest first).
    /// </summary>
    public async Task<List<EmailHistory>> GetByUserIdAsync(
        string userId,
        int skip = 0,
        int take = 50,
        CancellationToken cancellationToken = default)
    {
        return await _context.EmailHistory
            .AsNoTracking()
            .Where(e => e.RecipientUserId == userId)
            .OrderByDescending(e => e.SentAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Gets email history by status within a date range.
    /// </summary>
    public async Task<List<EmailHistory>> GetByStatusAsync(
        EmailHistoryStatus status,
        DateTime from,
        DateTime to,
        int skip = 0,
        int take = 100,
        CancellationToken cancellationToken = default)
    {
        return await _context.EmailHistory
            .AsNoTracking()
            .Where(e => e.Status == status && e.SentAt >= from && e.SentAt <= to)
            .OrderByDescending(e => e.SentAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Gets email delivery statistics for a date range.
    /// </summary>
    public async Task<EmailStatsResult> GetStatsAsync(
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken = default)
    {
        var stats = await _context.EmailHistory
            .AsNoTracking()
            .Where(e => e.SentAt >= from && e.SentAt <= to)
            .GroupBy(e => 1)
            .Select(g => new
            {
                TotalSent = g.Count(e => e.Status == EmailHistoryStatus.Sent),
                TotalFailed = g.Count(e => e.Status == EmailHistoryStatus.Failed),
                TotalBounced = g.Count(e => e.Status == EmailHistoryStatus.Bounced),
                Total = g.Count()
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (stats == null || stats.Total == 0)
        {
            return new EmailStatsResult
            {
                TotalSent = 0,
                TotalFailed = 0,
                TotalBounced = 0,
                FailureRate = 0.0,
                BounceRate = 0.0
            };
        }

        return new EmailStatsResult
        {
            TotalSent = stats.TotalSent,
            TotalFailed = stats.TotalFailed,
            TotalBounced = stats.TotalBounced,
            FailureRate = (double)stats.TotalFailed / stats.Total * 100,
            BounceRate = (double)stats.TotalBounced / stats.Total * 100
        };
    }

    /// <summary>
    /// Gets the number of bounces for a specific email address.
    /// </summary>
    public async Task<int> GetBounceCountAsync(
        string recipientEmail,
        CancellationToken cancellationToken = default)
    {
        return await _context.EmailHistory
            .AsNoTracking()
            .CountAsync(
                e => e.RecipientEmail == recipientEmail && e.Status == EmailHistoryStatus.Bounced,
                cancellationToken
            );
    }
}

