using Microsoft.EntityFrameworkCore;
using PromptVault.Infrastructure.Persistence; // Phase 3: Use Infrastructure DbContext

namespace PromptVault.Api.Services;

/// <summary>
/// Background service that enforces 50-version retention policy by archiving oldest versions using primary constructor pattern
/// </summary>
/// <param name="logger">Logger for diagnostic messages</param>
/// <param name="serviceProvider">Service provider for scoped service resolution</param>
/// <param name="configuration">Configuration provider for settings</param>
public class VersionArchivalService(
    ILogger<VersionArchivalService> logger,
    IServiceProvider serviceProvider,
    IConfiguration configuration) : BackgroundService
{
    // Default to 24 hours, configurable via appsettings
    private readonly TimeSpan _archivalInterval = TimeSpan.FromHours(
        configuration.GetValue<int>("VersionArchival:IntervalHours", 24));

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation(
            "Version Archival Service started. Interval: {Interval}",
            _archivalInterval
        );

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await Task.Delay(_archivalInterval, stoppingToken);
                await PerformArchivalAsync(stoppingToken);
            }
            catch (OperationCanceledException)
            {
                // Normal shutdown
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error during version archival cycle");
                // Continue to next cycle
            }
        }

        logger.LogInformation("Version Archival Service stopped");
    }

    private async Task PerformArchivalAsync(CancellationToken cancellationToken)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<PromptVaultDbContext>();

        logger.LogInformation("Starting version archival cycle");

        try
        {
            // Find all prompts with >50 active versions
            var promptsToArchive = await dbContext
                .PromptVersions.Where(v => v.ArchivedAt == null)
                .GroupBy(v => v.PromptId)
                .Where(g => g.Count() > 50)
                .Select(g => new { PromptId = g.Key, Count = g.Count() })
                .ToListAsync(cancellationToken);

            if (!promptsToArchive.Any())
            {
                logger.LogInformation("No prompts require archival (all within 50-version limit)");
                return;
            }

            int totalArchived = 0;
            var now = DateTime.UtcNow;

            foreach (var promptInfo in promptsToArchive)
            {
                // Get oldest versions beyond the 50-version limit
                var versionsToArchive = await dbContext
                    .PromptVersions.Where(v =>
                        v.PromptId == promptInfo.PromptId && v.ArchivedAt == null
                    )
                    .OrderBy(v => v.CreatedAt)
                    .Take(promptInfo.Count - 50)
                    .ToListAsync(cancellationToken);

                // Soft-delete by setting ArchivedAt
                foreach (var version in versionsToArchive)
                {
                    version.ArchivedAt = now;
                }

                await dbContext.SaveChangesAsync(cancellationToken);

                totalArchived += versionsToArchive.Count;

                // Structured logging (T127)
                logger.LogInformation(
                    "Archived versions: PromptId={PromptId} | ArchivedCount={ArchivedCount} | RetainedCount={RetainedCount}",
                    promptInfo.PromptId,
                    versionsToArchive.Count,
                    50
                );
            }

            logger.LogInformation(
                "Version archival cycle complete: TotalPrompts={TotalPrompts} | TotalVersionsArchived={TotalVersionsArchived}",
                promptsToArchive.Count,
                totalArchived
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error during version archival");
            throw;
        }
    }
}
