using Microsoft.EntityFrameworkCore;
using PromptVault.Application.Interfaces;
using PromptVault.Contracts.Notifications;
using PromptVault.Domain.Entities;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Infrastructure.Services;

/// <summary>
/// Service for querying email history and statistics (admin operations).
/// </summary>
public class EmailHistoryService : IEmailHistoryService
{
    private readonly PromptVaultDbContext _context;

    public EmailHistoryService(PromptVaultDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    /// <summary>
    /// Get paginated email history with optional filtering.
    /// </summary>
    public async Task<(List<EmailHistoryResponse> items, int totalCount)> GetEmailHistoryAsync(
        string? status = null,
        string? emailType = null,
        string? userId = null,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        int skip = 0,
        int take = 50,
        CancellationToken cancellationToken = default)
    {
        // Start with base query
        var query = _context.EmailQueue.AsNoTracking();

        // Apply filters
        if (!string.IsNullOrEmpty(status))
        {
            if (Enum.TryParse<EmailQueueStatus>(status, ignoreCase: true, out var statusEnum))
            {
                query = query.Where(e => e.Status == statusEnum);
            }
        }

        if (!string.IsNullOrEmpty(emailType))
        {
            query = query.Where(e => e.TemplateName == emailType);
        }

        if (!string.IsNullOrEmpty(userId))
        {
            query = query.Where(e => e.RecipientUserId == userId);
        }

        if (fromDate.HasValue)
        {
            query = query.Where(e => e.CreatedAt >= fromDate.Value);
        }

        if (toDate.HasValue)
        {
            query = query.Where(e => e.CreatedAt <= toDate.Value);
        }

        // Get total count
        var totalCount = await query.CountAsync(cancellationToken);

        // Apply pagination and ordering
        var items = await query
            .OrderByDescending(e => e.CreatedAt)
            .Skip(skip)
            .Take(Math.Min(take, 100)) // Max 100 per page
            .Select(e => new EmailHistoryResponse
            {
                Id = e.Id,
                UserId = e.RecipientUserId,
                RecipientEmail = e.RecipientEmail,
                Subject = e.Subject,
                EmailType = e.TemplateName ?? "Unknown",
                Status = e.Status.ToString(),
                Priority = GetPriorityName(e.Priority),
                Attempts = e.RetryCount,
                ErrorMessage = e.LastErrorMessage,
                QueuedAt = e.CreatedAt,
                SentAt = e.ProcessedAt,
                NextRetryAt = e.ScheduledFor
            })
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    /// <summary>
    /// Get email delivery statistics for a date range.
    /// </summary>
    public async Task<EmailStatsResponse> GetEmailStatsAsync(
        DateTime? fromDate = null,
        DateTime? toDate = null,
        CancellationToken cancellationToken = default)
    {
        // Build base query
        var query = _context.EmailQueue.AsNoTracking();

        if (fromDate.HasValue)
        {
            query = query.Where(e => e.CreatedAt >= fromDate.Value);
        }

        if (toDate.HasValue)
        {
            query = query.Where(e => e.CreatedAt <= toDate.Value);
        }

        // Get counts
        var totalQueued = await query.CountAsync(cancellationToken);
        var totalSent = await query.CountAsync(e => e.Status == EmailQueueStatus.Sent, cancellationToken);
        var totalFailed = await query.CountAsync(e => e.Status == EmailQueueStatus.Failed, cancellationToken);
        var totalPending = await query.CountAsync(e => e.Status == EmailQueueStatus.Pending, cancellationToken);

        // Calculate rates
        var successRate = totalQueued > 0 ? (decimal)totalSent / totalQueued * 100 : 0;
        var failureRate = totalQueued > 0 ? (decimal)totalFailed / totalQueued * 100 : 0;

        // Get counts by type
        var countsByType = await query
            .GroupBy(e => e.TemplateName ?? "Unknown")
            .Select(g => new { Type = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Type, x => x.Count, cancellationToken);

        // Get counts by status
        var countsByStatus = await query
            .GroupBy(e => e.Status)
            .Select(g => new { Status = g.Key.ToString(), Count = g.Count() })
            .ToDictionaryAsync(x => x.Status, x => x.Count, cancellationToken);

        // Calculate average attempts
        var averageAttempts = await query
            .Where(e => e.Status == EmailQueueStatus.Sent || e.Status == EmailQueueStatus.Failed)
            .AverageAsync(e => (decimal?)e.RetryCount, cancellationToken) ?? 0;

        return new EmailStatsResponse
        {
            TotalQueued = totalQueued,
            TotalSent = totalSent,
            TotalFailed = totalFailed,
            TotalPending = totalPending,
            SuccessRate = Math.Round(successRate, 2),
            FailureRate = Math.Round(failureRate, 2),
            CountsByType = countsByType,
            CountsByStatus = countsByStatus,
            AverageAttempts = Math.Round(averageAttempts, 2),
            FromDate = fromDate,
            ToDate = toDate
        };
    }

    /// <summary>
    /// Get current email queue status.
    /// </summary>
    public async Task<EmailQueueStatusResponse> GetQueueStatusAsync(
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        // Get counts
        var pendingCount = await _context.EmailQueue
            .CountAsync(e => e.Status == EmailQueueStatus.Pending, cancellationToken);

        var processingCount = await _context.EmailQueue
            .CountAsync(e => e.Status == EmailQueueStatus.Sending, cancellationToken);

        var retryCount = await _context.EmailQueue
            .CountAsync(e => e.Status == EmailQueueStatus.Pending && e.ScheduledFor > now, cancellationToken);

        // Get oldest pending
        var oldestPending = await _context.EmailQueue
            .Where(e => e.Status == EmailQueueStatus.Pending)
            .OrderBy(e => e.CreatedAt)
            .Select(e => e.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);

        // Get last sent
        var lastSent = await _context.EmailQueue
            .Where(e => e.Status == EmailQueueStatus.Sent)
            .OrderByDescending(e => e.ProcessedAt)
            .Select(e => e.ProcessedAt)
            .FirstOrDefaultAsync(cancellationToken);

        // Get counts by priority
        var countsByPriority = await _context.EmailQueue
            .Where(e => e.Status == EmailQueueStatus.Pending || e.Status == EmailQueueStatus.Sending)
            .GroupBy(e => e.Priority)
            .Select(g => new { Priority = GetPriorityName(g.Key), Count = g.Count() })
            .ToDictionaryAsync(x => x.Priority, x => x.Count, cancellationToken);

        // Get counts by type
        var countsByType = await _context.EmailQueue
            .Where(e => e.Status == EmailQueueStatus.Pending || e.Status == EmailQueueStatus.Sending)
            .GroupBy(e => e.TemplateName ?? "Unknown")
            .Select(g => new { Type = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Type, x => x.Count, cancellationToken);

        // Processor status (this would need integration with background worker)
        var processorRunning = processingCount > 0;

        return new EmailQueueStatusResponse
        {
            PendingCount = pendingCount,
            ProcessingCount = processingCount,
            RetryCount = retryCount,
            OldestPendingAt = oldestPending == default ? null : oldestPending,
            LastSentAt = lastSent,
            ProcessorRunning = processorRunning,
            LastProcessorRunAt = lastSent, // Approximate
            CountsByPriority = countsByPriority,
            CountsByType = countsByType
        };
    }

    /// <summary>
    /// Convert numeric priority to friendly name.
    /// </summary>
    private static string GetPriorityName(int priority)
    {
        return priority switch
        {
            >= 10 => "Critical",
            >= 5 => "High",
            > 0 => "Normal",
            0 => "Normal",
            _ => "Low"
        };
    }
}
