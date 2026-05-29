namespace PromptVault.Api.Configuration;

/// <summary>
/// Configuration for rate limiting settings.
/// </summary>
public class RateLimitingOptions
{
    public const string SectionName = "RateLimiting";

    /// <summary>
    /// Whether rate limiting is enabled.
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Rate limits for comment creation.
    /// </summary>
    public RateLimitConfig CommentCreation { get; set; } = new();

    /// <summary>
    /// Rate limits for comment voting.
    /// </summary>
    public RateLimitConfig CommentVoting { get; set; } = new();

    /// <summary>
    /// Rate limits for comment editing.
    /// </summary>
    public RateLimitConfig CommentEditing { get; set; } = new();
}

/// <summary>
/// Rate limit configuration for a specific operation.
/// </summary>
public class RateLimitConfig
{
    /// <summary>
    /// Maximum requests allowed per minute.
    /// </summary>
    public int MaxRequestsPerMinute { get; set; } = 10;

    /// <summary>
    /// Maximum requests allowed per hour.
    /// </summary>
    public int MaxRequestsPerHour { get; set; } = 100;
}
