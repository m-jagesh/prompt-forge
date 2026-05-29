using Microsoft.EntityFrameworkCore;
using PromptVault.Api.Infrastructure.AuditLogger;
using PromptVault.Infrastructure.Persistence; // Phase 3: Use Infrastructure DbContext

namespace PromptVault.Api.Infrastructure.Jobs;

/// <summary>
/// Background service to purge audit events older than the retention period (90 days).
/// Runs daily at 2 AM UTC.
/// </summary>
public class AuditRetentionJob : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<AuditRetentionJob> _logger;
    private readonly TimeSpan _retentionPeriod = TimeSpan.FromDays(90);
    private readonly TimeSpan _checkInterval = TimeSpan.FromHours(24);

    public AuditRetentionJob(IServiceProvider serviceProvider, ILogger<AuditRetentionJob> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Audit retention job started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                // Calculate time until next 2 AM UTC
                var now = DateTime.UtcNow;
                var next2Am = now.Date.AddDays(1).AddHours(2);
                if (now.Hour < 2)
                {
                    next2Am = now.Date.AddHours(2);
                }

                var delay = next2Am - now;
                _logger.LogInformation(
                    "Audit retention job scheduled to run at {NextRun} (in {Delay})",
                    next2Am,
                    delay
                );

                await Task.Delay(delay, stoppingToken);

                if (!stoppingToken.IsCancellationRequested)
                {
                    await RunRetentionPurgeAsync(stoppingToken);
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Error in audit retention job execution");
                // Wait 1 hour before retry on error
                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            }
        }

        _logger.LogInformation("Audit retention job stopped");
    }

    private async Task RunRetentionPurgeAsync(CancellationToken ct)
    {
        using var scope = _serviceProvider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<PromptVaultDbContext>();
        var auditLogger = scope.ServiceProvider.GetRequiredService<IAuditLogger>();

        var cutoffDate = DateTime.UtcNow.Subtract(_retentionPeriod);

        _logger.LogInformation(
            "Starting audit retention purge for events before {CutoffDate}",
            cutoffDate
        );

        try
        {
            // Log start of purge
            await auditLogger.LogAsync(
                eventType: "audit.retention.started",
                userId: null,
                sessionId: null,
                promptId: null,
                metadata: new Dictionary<string, string>
                {
                    ["cutoffDate"] = cutoffDate.ToString("O"),
                    ["retentionDays"] = _retentionPeriod.Days.ToString(),
                },
                ipAddress: "system",
                ct: ct
            );

            // Count records to be deleted
            var countToDelete = await db
                .AuditEvents.Where(e => e.OccurredAt < cutoffDate)
                .CountAsync(ct);

            if (countToDelete == 0)
            {
                _logger.LogInformation("No audit events to purge");
                return;
            }

            // Delete in batches to avoid locking issues
            const int batchSize = 1000;
            var totalDeleted = 0;

            while (true)
            {
                var batch = await db
                    .AuditEvents.Where(e => e.OccurredAt < cutoffDate)
                    .OrderBy(e => e.Id)
                    .Take(batchSize)
                    .ToListAsync(ct);

                if (batch.Count == 0)
                    break;

                db.AuditEvents.RemoveRange(batch);
                await db.SaveChangesAsync(ct);

                totalDeleted += batch.Count;
                _logger.LogInformation(
                    "Purged batch of {BatchSize} audit events ({TotalDeleted}/{CountToDelete})",
                    batch.Count,
                    totalDeleted,
                    countToDelete
                );

                // Small delay between batches
                await Task.Delay(100, ct);
            }

            // Log completion
            await auditLogger.LogAsync(
                eventType: "audit.retention.completed",
                userId: null,
                sessionId: null,
                promptId: null,
                metadata: new Dictionary<string, string>
                {
                    ["cutoffDate"] = cutoffDate.ToString("O"),
                    ["recordsDeleted"] = totalDeleted.ToString(),
                    ["retentionDays"] = _retentionPeriod.Days.ToString(),
                },
                ipAddress: "system",
                ct: ct
            );

            _logger.LogInformation(
                "Audit retention purge completed: {TotalDeleted} records deleted",
                totalDeleted
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during audit retention purge");

            // Log failure
            await auditLogger.LogAsync(
                eventType: "audit.retention.failed",
                userId: null,
                sessionId: null,
                promptId: null,
                metadata: new Dictionary<string, string>
                {
                    ["cutoffDate"] = cutoffDate.ToString("O"),
                    ["error"] = ex.Message,
                },
                ipAddress: "system",
                ct: ct
            );

            throw;
        }
    }
}
