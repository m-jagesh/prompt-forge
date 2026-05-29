using System.ComponentModel.DataAnnotations;

namespace PromptVault.Api.Configuration;

/// <summary>
/// Configuration settings for caching and sessions.
/// </summary>
public class CachingSettings
{
    /// <summary>
    /// Gets or sets the memory cache size limit (number of entries).
    /// </summary>
    [Range(10, 10000, ErrorMessage = "CacheSizeLimit must be between 10 and 10000")]
    public int CacheSizeLimit { get; set; } = 100;

    /// <summary>
    /// Gets or sets the compaction percentage when size limit is reached (0.0 to 1.0).
    /// </summary>
    [Range(0.1, 1.0, ErrorMessage = "CompactionPercentage must be between 0.1 and 1.0")]
    public double CompactionPercentage { get; set; } = 0.25;

    /// <summary>
    /// Gets or sets the session idle timeout in minutes.
    /// </summary>
    [Range(1, 1440, ErrorMessage = "SessionIdleTimeoutMinutes must be between 1 and 1440 (24 hours)")]
    public int SessionIdleTimeoutMinutes { get; set; } = 30;

    /// <summary>
    /// Gets or sets the session cookie name.
    /// </summary>
    [Required(ErrorMessage = "Session cookie name is required")]
    public string SessionCookieName { get; set; } = ".PromptVault.Session";

    /// <summary>
    /// Gets or sets whether the session cookie is HTTP only.
    /// </summary>
    public bool SessionCookieHttpOnly { get; set; } = true;

    /// <summary>
    /// Gets or sets whether the session cookie is essential.
    /// </summary>
    public bool SessionCookieIsEssential { get; set; } = true;

    /// <summary>
    /// Gets or sets whether caching is enabled.
    /// </summary>
    public bool Enabled { get; set; } = true;
}
