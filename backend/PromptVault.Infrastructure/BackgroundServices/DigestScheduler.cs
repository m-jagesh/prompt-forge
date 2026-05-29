using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PromptVault.Application.Interfaces;

namespace PromptVault.Infrastructure.BackgroundServices;

/// <summary>
/// Background service that generates and queues weekly digest emails.
/// Runs every Monday at 9:00 AM UTC.
/// </summary>
public class DigestScheduler : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<DigestScheduler> _logger;

    // Schedule configuration
    private const int CheckIntervalMinutes = 60; // Check every hour
    private const DayOfWeek ScheduledDay = DayOfWeek.Monday;
    private const int ScheduledHour = 9; // 9:00 AM UTC

    public DigestScheduler(
        IServiceProvider serviceProvider,
        ILogger<DigestScheduler> logger)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            "Digest Scheduler started. Scheduled for {Day} at {Hour}:00 UTC. Check interval: {Interval} minutes",
            ScheduledDay, ScheduledHour, CheckIntervalMinutes);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await CheckAndRunDigestAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in digest scheduler");
            }

            // Wait before next check
            await Task.Delay(TimeSpan.FromMinutes(CheckIntervalMinutes), stoppingToken);
        }

        _logger.LogInformation("Digest Scheduler stopped");
    }

    /// <summary>
    /// Checks if it's time to run the digest and executes if needed.
    /// </summary>
    private async Task CheckAndRunDigestAsync(CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;

        // Check if it's the scheduled day and hour
        if (now.DayOfWeek != ScheduledDay)
        {
            _logger.LogDebug("Not scheduled day. Current: {CurrentDay}, Scheduled: {ScheduledDay}", 
                now.DayOfWeek, ScheduledDay);
            return;
        }

        if (now.Hour != ScheduledHour)
        {
            _logger.LogDebug("Not scheduled hour. Current: {CurrentHour}, Scheduled: {ScheduledHour}", 
                now.Hour, ScheduledHour);
            return;
        }

        // Check if digest has already been run this hour
        // Use a simple file lock to prevent duplicate runs
        var lockFile = Path.Combine(Path.GetTempPath(), $"digest-{now:yyyyMMdd-HH}.lock");
        
        if (File.Exists(lockFile))
        {
            _logger.LogDebug("Digest already processed for {DateTime}", now.ToString("yyyy-MM-dd HH:00"));
            return;
        }

        _logger.LogInformation("Scheduled time reached. Generating weekly digests...");

        try
        {
            using var scope = _serviceProvider.CreateScope();
            var digestService = scope.ServiceProvider.GetRequiredService<IDigestService>();

            var queuedCount = await digestService.GenerateAndQueueAllWeeklyDigestsAsync(cancellationToken);

            _logger.LogInformation("Weekly digest generation complete. Queued {Count} emails", queuedCount);

            // Create lock file to prevent duplicate runs
            await File.WriteAllTextAsync(lockFile, now.ToString("O"), cancellationToken);

            // Clean up old lock files (older than 7 days)
            CleanupOldLockFiles();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate weekly digests");
            throw;
        }
    }

    /// <summary>
    /// Removes lock files older than 7 days.
    /// </summary>
    private void CleanupOldLockFiles()
    {
        try
        {
            var tempPath = Path.GetTempPath();
            var lockFiles = Directory.GetFiles(tempPath, "digest-*.lock");
            var cutoffDate = DateTime.UtcNow.AddDays(-7);

            foreach (var file in lockFiles)
            {
                try
                {
                    var fileInfo = new FileInfo(file);
                    if (fileInfo.CreationTimeUtc < cutoffDate)
                    {
                        fileInfo.Delete();
                        _logger.LogDebug("Deleted old lock file: {File}", file);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to delete old lock file: {File}", file);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to cleanup old lock files");
        }
    }
}
