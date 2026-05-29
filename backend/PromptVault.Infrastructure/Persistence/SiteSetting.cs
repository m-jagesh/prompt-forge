namespace PromptVault.Infrastructure.Persistence;

/// <summary>
/// Infrastructure entity for site-wide settings
/// Stores configuration values that can be modified at runtime
/// </summary>
public class SiteSetting
{
    public int Id { get; set; }
    
    /// <summary>
    /// Unique key identifying the setting (e.g., "site.name", "email.smtp.host")
    /// </summary>
    public string Key { get; set; } = string.Empty;
    
    /// <summary>
    /// Setting value stored as string (will be parsed based on ValueType)
    /// </summary>
    public string Value { get; set; } = string.Empty;
    
    /// <summary>
    /// Data type of the value: string, int, bool, json
    /// </summary>
    public string ValueType { get; set; } = "string";
    
    /// <summary>
    /// Category for grouping related settings (general, email, maintenance, content_policy)
    /// </summary>
    public string Category { get; set; } = "general";
    
    /// <summary>
    /// Human-readable description of what this setting does
    /// </summary>
    public string? Description { get; set; }
    
    /// <summary>
    /// Whether this setting is visible in the admin UI
    /// </summary>
    public bool IsPublic { get; set; } = true;
    
    /// <summary>
    /// Whether this setting contains sensitive data (passwords, API keys)
    /// </summary>
    public bool IsSensitive { get; set; } = false;
    
    /// <summary>
    /// When this setting was last modified
    /// </summary>
    public DateTime UpdatedAt { get; set; }
    
    /// <summary>
    /// User ID who last modified this setting
    /// </summary>
    public string? UpdatedBy { get; set; }
    
    /// <summary>
    /// Navigation property to the user who updated this setting
    /// </summary>
    public ApplicationUser? UpdatedByUser { get; set; }
}
