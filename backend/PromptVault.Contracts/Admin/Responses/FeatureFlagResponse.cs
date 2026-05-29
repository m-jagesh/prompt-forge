namespace PromptVault.Contracts.Admin.Responses;

/// <summary>
/// Response containing a single feature flag
/// </summary>
public class FeatureFlagResponse
{
    /// <summary>
    /// Unique identifier
    /// </summary>
    public int Id { get; set; }
    
    /// <summary>
    /// Feature key (e.g., "enable_comments", "enable_ratings")
    /// </summary>
    public string Key { get; set; } = string.Empty;
    
    /// <summary>
    /// Whether feature is enabled
    /// </summary>
    public bool IsEnabled { get; set; }
    
    /// <summary>
    /// Human-readable feature name
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Feature description
    /// </summary>
    public string? Description { get; set; }
    
    /// <summary>
    /// Last update timestamp
    /// </summary>
    public DateTime UpdatedAt { get; set; }
    
    /// <summary>
    /// User who last toggled this flag
    /// </summary>
    public string? UpdatedBy { get; set; }
    
    /// <summary>
    /// Display name of user who updated
    /// </summary>
    public string? UpdatedByName { get; set; }
}

/// <summary>
/// Response containing all feature flags
/// </summary>
public class FeatureFlagsResponse
{
    /// <summary>
    /// All feature flags
    /// </summary>
    public List<FeatureFlagResponse> Flags { get; set; } = new();
    
    /// <summary>
    /// Total count of flags
    /// </summary>
    public int TotalCount { get; set; }
    
    /// <summary>
    /// Count of enabled flags
    /// </summary>
    public int EnabledCount { get; set; }
}
