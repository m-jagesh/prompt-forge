using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Infrastructure.Services;

/// <summary>
/// Background service for automatic journey data retention and cleanup
/// v1.5: Data Retention Enhancement (Nov 8, 2025)
/// 
/// This service runs daily at 2 AM to delete journey events older than the configured retention period.
/// Default retention: 90 days
/// </summary>
public class JourneyDataRetentionService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<JourneyDataRetentionService> _logger;
    private readonly TimeSpan _checkInterval = TimeSpan.FromHours(24); // Check daily
    private DateTime _lastCleanupDate = DateTime.MinValue;
    private int _lastDeletedCount = 0;

    public JourneyDataRetentionService(
        IServiceScopeFactory scopeFactory,
        ILogger<JourneyDataRetentionService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public DateTime LastCleanupDate => _lastCleanupDate;
    public int LastDeletedCount => _lastDeletedCount;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Journey Data Retention Service started");

        // Calculate next run time (2 AM today or tomorrow)
        var now = DateTime.UtcNow;
        var nextRun = new DateTime(now.Year, now.Month, now.Day, 2, 0, 0, DateTimeKind.Utc);
        if (nextRun <= now)
        {
            nextRun = nextRun.AddDays(1);
        }

        var delay = nextRun - now;
        _logger.LogInformation(
            "Journey data retention scheduled to run at {NextRun} (in {Delay})",
            nextRun,
            delay);

        // Wait until first scheduled run
        await Task.Delay(delay, stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await PerformCleanupAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during journey data cleanup");
            }

            // Wait until next run (24 hours)
            await Task.Delay(_checkInterval, stoppingToken);
        }
    }

    /// <summary>
    /// Performs the actual cleanup by deleting old journey events
    /// </summary>
    public async Task<int> PerformCleanupAsync(CancellationToken cancellationToken = default)
    {
        using var scope = _scopeFactory.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<PromptVaultDbContext>();

        // Get retention days from settings (default 90 days)
        var retentionDays = await GetRetentionDaysAsync(dbContext, cancellationToken);
        var cutoffDate = DateTime.UtcNow.AddDays(-retentionDays);

        _logger.LogInformation(
            "Starting journey data cleanup. Deleting events older than {CutoffDate} (retention: {Days} days)",
            cutoffDate,
            retentionDays);

        // Delete old events
        var deletedCount = await dbContext.Database.ExecuteSqlRawAsync(
            "DELETE FROM user_journey_events WHERE timestamp < {0}",
            cutoffDate);

        _lastCleanupDate = DateTime.UtcNow;
        _lastDeletedCount = deletedCount;

        _logger.LogInformation(
            "Journey data cleanup completed. Deleted {Count} old events",
            deletedCount);

        return deletedCount;
    }

    /// <summary>
    /// Gets the retention period from site settings
    /// </summary>
    private async Task<int> GetRetentionDaysAsync(
        PromptVaultDbContext dbContext,
        CancellationToken cancellationToken)
    {
        try
        {
            var setting = await dbContext.SiteSettings
                .FirstOrDefaultAsync(
                    s => s.Key == "journey_data_retention_days",
                    cancellationToken);

            if (setting != null && int.TryParse(setting.Value, out var days))
            {
                return days;
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to read retention days from settings, using default");
        }

        return 90; // Default to 90 days
    }
}
