using PromptVault.Infrastructure.Services;

namespace PromptVault.Api.Services;

/// <summary>
/// Background service to warm up cache on application startup
/// PERF-006: Cache warming for categories, tags, and feature flags
/// </summary>
public class CacheWarmupService : IHostedService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<CacheWarmupService> _logger;

    public CacheWarmupService(
        IServiceProvider serviceProvider,
        ILogger<CacheWarmupService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Starting cache warmup...");

        using var scope = _serviceProvider.CreateScope();

        try
        {
            // Warm up category cache
            var categoryService = scope.ServiceProvider.GetRequiredService<ICategoryService>();
            var categories = await categoryService.GetAllCategoriesAsync(cancellationToken);
            _logger.LogInformation("Warmed up {Count} categories", categories.Count);

            // Warm up popular tags
            var tags = await categoryService.GetPopularTagsAsync(50, cancellationToken);
            _logger.LogInformation("Warmed up {Count} popular tags", tags.Count);

            // Warm up feature flags
            var featureFlagService = scope.ServiceProvider.GetRequiredService<IFeatureFlagCacheService>();
            var features = await featureFlagService.GetAllFeaturesAsync(cancellationToken);
            _logger.LogInformation("Warmed up {Count} feature flags", features.Count);

            _logger.LogInformation("Cache warmup completed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Cache warmup failed");
            // Don't throw - allow app to start even if warmup fails
        }
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Cache warmup service stopping");
        return Task.CompletedTask;
    }
}
