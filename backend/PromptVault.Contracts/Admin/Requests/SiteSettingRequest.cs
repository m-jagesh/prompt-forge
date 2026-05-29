using System.ComponentModel.DataAnnotations;

namespace PromptVault.Contracts.Admin.Requests;

/// <summary>
/// Request to update a site setting value
/// </summary>
public class UpdateSiteSettingRequest
{
    /// <summary>
    /// New value for the setting
    /// </summary>
    [Required]
    public string Value { get; set; } = string.Empty;
}

/// <summary>
/// Request to toggle a feature flag
/// </summary>
public class UpdateFeatureFlagRequest
{
    /// <summary>
    /// Whether the feature should be enabled
    /// </summary>
    [Required]
    public bool IsEnabled { get; set; }
}

/// <summary>
/// Request to create a new site setting
/// </summary>
public class CreateSiteSettingRequest
{
    /// <summary>
    /// Setting key (must be unique)
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string Key { get; set; } = string.Empty;
    
    /// <summary>
    /// Setting value
    /// </summary>
    [Required]
    public string Value { get; set; } = string.Empty;
    
    /// <summary>
    /// Data type: string, int, bool, json
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string ValueType { get; set; } = "string";
    
    /// <summary>
    /// Category: general, email, maintenance, content_policy
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string Category { get; set; } = "general";
    
    /// <summary>
    /// Description of the setting
    /// </summary>
    public string? Description { get; set; }
    
    /// <summary>
    /// Whether visible in admin UI
    /// </summary>
    public bool IsPublic { get; set; } = true;
    
    /// <summary>
    /// Whether contains sensitive data
    /// </summary>
    public bool IsSensitive { get; set; } = false;
}
