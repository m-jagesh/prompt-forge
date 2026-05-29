namespace PromptVault.Contracts.Metadata;

/// <summary>
/// Response containing a list of metadata options
/// </summary>
public class MetadataOptionsResponse
{
    /// <summary>
    /// List of metadata options
    /// </summary>
    public List<MetadataOption> Options { get; set; } = new();
}

/// <summary>
/// A single metadata option (Prompt Type, AI Model, or Programming Language)
/// </summary>
public class MetadataOption
{
    /// <summary>
    /// Internal name (used as value)
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Display name shown to users
    /// </summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>
    /// Icon emoji (for prompt types only)
    /// </summary>
    public string? Icon { get; set; }

    /// <summary>
    /// Display order for sorting
    /// </summary>
    public int DisplayOrder { get; set; }
}
