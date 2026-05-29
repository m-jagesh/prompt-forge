using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PromptVault.Infrastructure.Interfaces;

namespace PromptVault.Api.Controllers.Admin;

/// <summary>
/// Admin controller for cache management and monitoring
/// PERF-006: Cache metrics and invalidation endpoints
/// </summary>
[ApiController]
[Route("api/v2/admin/cache")]
[Authorize(Roles = "Admin")]
public class CacheController : ControllerBase
{
    private readonly ICacheService _cache;
    private readonly ILogger<CacheController> _logger;

    public CacheController(ICacheService cache, ILogger<CacheController> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    /// <summary>
    /// Get cache statistics
    /// </summary>
    [HttpGet("stats")]
    [ProducesResponseType(typeof(CacheStatisticsResponse), StatusCodes.Status200OK)]
    public ActionResult<CacheStatisticsResponse> GetStatistics()
    {
        var stats = _cache.GetStatistics();
        
        return Ok(new CacheStatisticsResponse
        {
            TotalRequests = stats.TotalRequests,
            CacheHits = stats.CacheHits,
            CacheMisses = stats.CacheMisses,
            HitRate = stats.HitRate,
            CurrentSize = stats.CurrentSize,
            TotalEvictions = stats.TotalEvictions
        });
    }

    /// <summary>
    /// Clear entire cache (use with caution)
    /// </summary>
    [HttpPost("clear")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult ClearCache()
    {
        _cache.Clear();
        _logger.LogWarning("Cache cleared by admin user: {UserId}", User.Identity?.Name);
        
        return Ok(new { message = "Cache cleared successfully" });
    }

    /// <summary>
    /// Remove cache entries by pattern
    /// </summary>
    [HttpDelete("pattern/{pattern}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult RemoveByPattern(string pattern)
    {
        _cache.RemoveByPattern(pattern);
        _logger.LogInformation("Cache entries removed by pattern: {Pattern}, Admin: {UserId}", 
            pattern, User.Identity?.Name);
        
        return Ok(new { message = $"Cache entries matching '{pattern}' removed" });
    }
}

/// <summary>
/// Response model for cache statistics
/// </summary>
public class CacheStatisticsResponse
{
    public long TotalRequests { get; set; }
    public long CacheHits { get; set; }
    public long CacheMisses { get; set; }
    public double HitRate { get; set; }
    public int CurrentSize { get; set; }
    public long TotalEvictions { get; set; }
}
