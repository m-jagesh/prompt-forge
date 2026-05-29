using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PromptVault.Infrastructure.Interfaces;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Infrastructure.Services;

/// <summary>
/// Service for managing categories and tags with caching
/// PERF-006: Category and tag caching with 24h/1h TTL
/// </summary>
public interface ICategoryService
{
    Task<List<string>> GetAllCategoriesAsync(CancellationToken cancellationToken = default);
    Task<List<string>> GetPopularTagsAsync(int limit = 50, CancellationToken cancellationToken = default);
    void InvalidateCategoryCache();
    void InvalidateTagCache();
}

public class CategoryService : ICategoryService
{
    private readonly PromptVaultDbContext _context;
    private readonly ICacheService _cache;
    private readonly ILogger<CategoryService> _logger;

    private const string CategoriesCacheKey = "categories:all";
    private const string PopularTagsCacheKey = "tags:popular:{0}"; // {0} = limit
    private static readonly TimeSpan CategoryCacheDuration = TimeSpan.FromHours(24); // 24 hours
    private static readonly TimeSpan TagCacheDuration = TimeSpan.FromHours(1); // 1 hour (tags change more often)

    public CategoryService(
        PromptVaultDbContext context,
        ICacheService cache,
        ILogger<CategoryService> logger)
    {
        _context = context;
        _cache = cache;
        _logger = logger;
    }

    public async Task<List<string>> GetAllCategoriesAsync(CancellationToken cancellationToken = default)
    {
        return await _cache.GetOrSetAsync(
            CategoriesCacheKey,
            async () =>
            {
                _logger.LogInformation("Fetching categories (prompt types) from database");
                return await _context.Prompts
                    .Where(p => p.Metadata != null && !string.IsNullOrEmpty(p.Metadata.PromptType))
                    .Select(p => p.Metadata.PromptType!)
                    .Distinct()
                    .OrderBy(c => c)
                    .ToListAsync(cancellationToken);
            },
            absoluteExpiration: CategoryCacheDuration,
            cancellationToken: cancellationToken
        ) ?? new List<string>();
    }

    public async Task<List<string>> GetPopularTagsAsync(int limit = 50, CancellationToken cancellationToken = default)
    {
        var cacheKey = string.Format(PopularTagsCacheKey, limit);

        return await _cache.GetOrSetAsync(
            cacheKey,
            async () =>
            {
                _logger.LogInformation("Fetching popular tags from database (limit: {Limit})", limit);
                
                // Get all prompts with metadata (can't filter JSON collections in SQL)
                var promptsWithTags = await _context.Prompts
                    .Where(p => p.Metadata != null)
                    .Select(p => p.Metadata.UseCaseTags)
                    .ToListAsync(cancellationToken);

                // Count tag occurrences
                var tagCounts = new Dictionary<string, int>();
                foreach (var tags in promptsWithTags)
                {
                    // Skip null or empty tag lists
                    if (tags == null || tags.Count == 0)
                        continue;
                        
                    foreach (var tag in tags)
                    {
                        if (!string.IsNullOrWhiteSpace(tag))
                        {
                            tagCounts[tag] = tagCounts.GetValueOrDefault(tag, 0) + 1;
                        }
                    }
                }

                return tagCounts
                    .OrderByDescending(kvp => kvp.Value)
                    .Take(limit)
                    .Select(kvp => kvp.Key)
                    .ToList();
            },
            absoluteExpiration: TagCacheDuration,
            cancellationToken: cancellationToken
        ) ?? new List<string>();
    }

    public void InvalidateCategoryCache()
    {
        _cache.Remove(CategoriesCacheKey);
        _logger.LogInformation("Category cache invalidated");
    }

    public void InvalidateTagCache()
    {
        _cache.RemoveByPattern("tags:popular:");
        _logger.LogInformation("Tag cache invalidated");
    }
}
