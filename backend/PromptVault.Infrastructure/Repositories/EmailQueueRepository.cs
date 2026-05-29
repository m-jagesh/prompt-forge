using Microsoft.EntityFrameworkCore;
using PromptVault.Domain.Entities;
using PromptVault.Domain.Repositories;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Infrastructure.Repositories;

/// <summary>
/// Repository for managing email queue operations with EF Core.
/// </summary>
public class EmailQueueRepository : IEmailQueueRepository
{
    private readonly PromptVaultDbContext _context;

    public EmailQueueRepository(PromptVaultDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Adds a new email to the queue.
    /// </summary>
    public async Task AddAsync(EmailQueue email, CancellationToken cancellationToken = default)
    {
        await _context.EmailQueue.AddAsync(email, cancellationToken);
    }

    /// <summary>
    /// Gets an email by its ID.
    /// </summary>
    public async Task<EmailQueue?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        return await _context.EmailQueue
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }

    /// <summary>
    /// Gets pending emails ready to be sent, ordered by priority and created date.
    /// </summary>
    public async Task<List<EmailQueue>> GetPendingEmailsAsync(
        int batchSize = 10,
        CancellationToken cancellationToken = default)
    {
        return await _context.EmailQueue
            .AsNoTracking()
            .Where(e => e.Status == EmailQueueStatus.Pending && e.RetryCount < 3)
            .OrderByDescending(e => e.Priority)
            .ThenBy(e => e.CreatedAt)
            .Take(batchSize)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Updates an existing email in the queue.
    /// </summary>
    public void Update(EmailQueue email)
    {
        _context.EmailQueue.Update(email);
    }

    /// <summary>
    /// Gets the count of pending emails in the queue.
    /// </summary>
    public async Task<int> GetPendingCountAsync(CancellationToken cancellationToken = default)
    {
        return await _context.EmailQueue
            .AsNoTracking()
            .CountAsync(e => e.Status == EmailQueueStatus.Pending, cancellationToken);
    }

    /// <summary>
    /// Gets the count of emails sent today for a specific recipient (for rate limiting).
    /// </summary>
    public async Task<int> GetTodayCountForRecipientAsync(
        string recipientEmail,
        CancellationToken cancellationToken = default)
    {
        var today = DateTime.UtcNow.Date;

        return await _context.EmailQueue
            .AsNoTracking()
            .CountAsync(
                e => e.RecipientEmail == recipientEmail
                    && e.ProcessedAt != null
                    && e.ProcessedAt.Value.Date == today,
                cancellationToken
            );
    }

    /// <summary>
    /// Checks if a duplicate email exists (same recipient, template, and recent timestamp).
    /// </summary>
    public async Task<bool> IsDuplicateAsync(
        string recipientEmail,
        string? templateName,
        int withinMinutes = 10,
        CancellationToken cancellationToken = default)
    {
        var cutoffTime = DateTime.UtcNow.AddMinutes(-withinMinutes);

        return await _context.EmailQueue
            .AsNoTracking()
            .AnyAsync(
                e => e.RecipientEmail == recipientEmail
                    && e.TemplateName == templateName
                    && e.CreatedAt >= cutoffTime,
                cancellationToken
            );
    }
}

