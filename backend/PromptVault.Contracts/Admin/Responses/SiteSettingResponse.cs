namespace PromptVault.Contracts.Admin.Responses;

/// <summary>
/// Response containing a single site setting
/// </summary>
public class SiteSettingResponse
{
    /// <summary>
    /// Unique identifier
    /// </summary>
    public int Id { get; set; }
    
    /// <summary>
    /// Setting key (e.g., "site.name", "email.smtp.host")
    /// </summary>
    public string Key { get; set; } = string.Empty;
    
    /// <summary>
    /// Setting value (masked if sensitive)
    /// </summary>
    public string Value { get; set; } = string.Empty;
    
    /// <summary>
    /// Data type: string, int, bool, json
    /// </summary>
    public string ValueType { get; set; } = "string";
    
    /// <summary>
    /// Category for grouping: general, email, maintenance, content_policy
    /// </summary>
    public string Category { get; set; } = "general";
    
    /// <summary>
    /// Human-readable description
    /// </summary>
    public string? Description { get; set; }
    
    /// <summary>
    /// Whether visible in admin UI
    /// </summary>
    public bool IsPublic { get; set; }
    
    /// <summary>
    /// Whether contains sensitive data (password, API key)
    /// </summary>
    public bool IsSensitive { get; set; }
    
    /// <summary>
    /// Last update timestamp
    /// </summary>
    public DateTime UpdatedAt { get; set; }
    
    /// <summary>
    /// User who last updated this setting
    /// </summary>
    public string? UpdatedBy { get; set; }
    
    /// <summary>
    /// Display name of user who updated
    /// </summary>
    public string? UpdatedByName { get; set; }
}

/// <summary>
/// Response containing all settings grouped by category
/// </summary>
public class SiteSettingsResponse
{
    /// <summary>
    /// All site settings
    /// </summary>
    public List<SiteSettingResponse> Settings { get; set; } = new();
    
    /// <summary>
    /// Total count of settings
    /// </summary>
    public int TotalCount { get; set; }
    
    /// <summary>
    /// Available categories
    /// </summary>
    public List<string> Categories { get; set; } = new();
}
