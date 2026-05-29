namespace PromptVault.Infrastructure.Persistence;

/// <summary>
/// Infrastructure entity for feature flags
/// Enables/disables features at runtime without code deployment
/// </summary>
public class FeatureFlag
{
    public int Id { get; set; }
    
    /// <summary>
    /// Unique key identifying the feature (e.g., "enable_comments", "enable_ratings")
    /// </summary>
    public string Key { get; set; } = string.Empty;
    
    /// <summary>
    /// Whether this feature is currently enabled
    /// </summary>
    public bool IsEnabled { get; set; } = true;
    
    /// <summary>
    /// Human-readable name of the feature
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Description of what this feature does
    /// </summary>
    public string? Description { get; set; }
    
    /// <summary>
    /// When this flag was last toggled
    /// </summary>
    public DateTime UpdatedAt { get; set; }
    
    /// <summary>
    /// User ID who last toggled this flag
    /// </summary>
    public string? UpdatedBy { get; set; }
    
    /// <summary>
    /// Navigation property to the user who updated this flag
    /// </summary>
    public ApplicationUser? UpdatedByUser { get; set; }
}
