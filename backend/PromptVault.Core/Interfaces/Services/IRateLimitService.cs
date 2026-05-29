namespace PromptVault.Core.Interfaces.Services;

/// <summary>
/// Service for implementing rate limiting to prevent abuse and spam.
/// </summary>
public interface IRateLimitService
{
    /// <summary>
    /// Checks if a request is allowed based on rate limits.
    /// </summary>
    /// <param name="key">Unique identifier for the rate limit (e.g., "comment_create_{userId}", "vote_{ipAddress}")</param>
    /// <param name="maxRequests">Maximum number of requests allowed in the time window</param>
    /// <param name="timeWindowSeconds">Time window in seconds</param>
    /// <returns>True if request is allowed, false if rate limit exceeded</returns>
    Task<bool> IsRequestAllowedAsync(string key, int maxRequests, int timeWindowSeconds);

    /// <summary>
    /// Gets the remaining number of requests allowed in the current window.
    /// </summary>
    /// <param name="key">Unique identifier for the rate limit</param>
    /// <param name="maxRequests">Maximum number of requests allowed</param>
    /// <param name="timeWindowSeconds">Time window in seconds</param>
    /// <returns>Number of remaining requests, or -1 if limit exceeded</returns>
    Task<int> GetRemainingRequestsAsync(string key, int maxRequests, int timeWindowSeconds);

    /// <summary>
    /// Gets the time in seconds until the rate limit resets.
    /// </summary>
    /// <param name="key">Unique identifier for the rate limit</param>
    /// <returns>Seconds until reset, or 0 if no limit is active</returns>
    Task<int> GetSecondsUntilResetAsync(string key);
}
