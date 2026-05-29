namespace PromptVault.Api.Configuration;

/// <summary>
/// Configuration options for rate limiting
/// </summary>
public class RateLimitOptions
{
    public const string SectionName = "RateLimiting";

    /// <summary>
    /// Authentication endpoint limits (strictest)
    /// </summary>
    public RateLimitTier Authentication { get; set; } = new()
    {
        RequestsPerMinute = 5,
        RequestsPerHour = 10
    };

    /// <summary>
    /// Write operation limits (strict)
    /// </summary>
    public RateLimitTier WriteOperations { get; set; } = new()
    {
        RequestsPerMinute = 10,
        RequestsPerHour = 100
    };

    /// <summary>
    /// Read operation limits (relaxed)
    /// </summary>
    public RateLimitTier ReadOperations { get; set; } = new()
    {
        RequestsPerMinute = 60,
        RequestsPerHour = 600
    };

    /// <summary>
    /// Admin operation limits (very strict)
    /// </summary>
    public RateLimitTier AdminOperations { get; set; } = new()
    {
        RequestsPerMinute = 20,
        RequestsPerHour = 200
    };

    /// <summary>
    /// IP blocking settings
    /// </summary>
    public IpBlockingOptions IpBlocking { get; set; } = new();

    /// <summary>
    /// Whether rate limiting is enabled
    /// </summary>
    public bool Enabled { get; set; } = true;
}

/// <summary>
/// Rate limit tier configuration
/// </summary>
public class RateLimitTier
{
    /// <summary>
    /// Maximum requests allowed per minute
    /// </summary>
    public int RequestsPerMinute { get; set; }

    /// <summary>
    /// Maximum requests allowed per hour
    /// </summary>
    public int RequestsPerHour { get; set; }
}

/// <summary>
/// IP blocking configuration
/// </summary>
public class IpBlockingOptions
{
    /// <summary>
    /// Multiplier for triggering automatic IP block (e.g., 10x the limit)
    /// </summary>
    public int ViolationMultiplier { get; set; } = 10;

    /// <summary>
    /// Duration to block an IP address (in hours)
    /// </summary>
    public int BlockDurationHours { get; set; } = 24;

    /// <summary>
    /// Whether to enable automatic IP blocking
    /// </summary>
    public bool AutoBlockEnabled { get; set; } = true;

    /// <summary>
    /// Whitelisted IP addresses (never blocked)
    /// </summary>
    public List<string> Whitelist { get; set; } = new();
}
