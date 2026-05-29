namespace PromptVault.Infrastructure.Interfaces;

/// <summary>
/// Service for managing in-memory cache with invalidation support
/// PERF-006: Cache service for static and semi-static data
/// </summary>
public interface ICacheService
{
    /// <summary>
    /// Get value from cache or execute factory function if not found
    /// </summary>
    Task<T?> GetOrSetAsync<T>(
        string key,
        Func<Task<T>> factory,
        TimeSpan? absoluteExpiration = null,
        TimeSpan? slidingExpiration = null,
        CancellationToken cancellationToken = default
    ) where T : class;

    /// <summary>
    /// Get value from cache
    /// </summary>
    T? Get<T>(string key) where T : class;

    /// <summary>
    /// Set value in cache
    /// </summary>
    void Set<T>(string key, T value, TimeSpan? absoluteExpiration = null, TimeSpan? slidingExpiration = null) where T : class;

    /// <summary>
    /// Remove value from cache
    /// </summary>
    void Remove(string key);

    /// <summary>
    /// Remove all keys matching pattern
    /// </summary>
    void RemoveByPattern(string pattern);

    /// <summary>
    /// Clear all cache entries
    /// </summary>
    void Clear();

    /// <summary>
    /// Get cache statistics (hit rate, size, etc.)
    /// </summary>
    CacheStatistics GetStatistics();
}

/// <summary>
/// Cache performance statistics
/// </summary>
public class CacheStatistics
{
    public long TotalRequests { get; set; }
    public long CacheHits { get; set; }
    public long CacheMisses { get; set; }
    public double HitRate => TotalRequests > 0 ? (double)CacheHits / TotalRequests * 100 : 0;
    public int CurrentSize { get; set; }
    public long TotalEvictions { get; set; }
}
