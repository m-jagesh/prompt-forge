namespace PromptVault.Contracts.Admin.MetadataConfig;

/// <summary>
/// Response containing prompt type configuration details.
/// </summary>
public class PromptTypeConfigResponse
{
    /// <summary>
    /// Unique identifier.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Unique name of the prompt type.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Display name shown to users.
    /// </summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>
    /// Icon emoji (e.g., "💻", "✍️").
    /// </summary>
    public string? IconEmoji { get; set; }

    /// <summary>
    /// Whether this prompt type is active.
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// Sort order for display (0-based).
    /// </summary>
    public int SortOrder { get; set; }

    /// <summary>
    /// Number of prompts using this type.
    /// </summary>
    public int UsageCount { get; set; }

    /// <summary>
    /// When this was created (UTC).
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// When this was last updated (UTC).
    /// </summary>
    public DateTime UpdatedAt { get; set; }
}

/// <summary>
/// Response containing a list of prompt types.
/// </summary>
public class PromptTypeConfigListResponse
{
    /// <summary>
    /// List of prompt types.
    /// </summary>
    public List<PromptTypeConfigResponse> Items { get; set; } = new();

    /// <summary>
    /// Total count of items.
    /// </summary>
    public int TotalCount { get; set; }
}

/// <summary>
/// Response containing AI model configuration details.
/// </summary>
public class AiModelConfigResponse
{
    /// <summary>
    /// Unique identifier.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Unique name of the AI model.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Display name shown to users.
    /// </summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>
    /// Whether this AI model is active.
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// Sort order for display (0-based).
    /// </summary>
    public int SortOrder { get; set; }

    /// <summary>
    /// Number of prompts using this model.
    /// </summary>
    public int UsageCount { get; set; }

    /// <summary>
    /// When this was created (UTC).
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// When this was last updated (UTC).
    /// </summary>
    public DateTime UpdatedAt { get; set; }
}

/// <summary>
/// Response containing a list of AI models.
/// </summary>
public class AiModelConfigListResponse
{
    /// <summary>
    /// List of AI models.
    /// </summary>
    public List<AiModelConfigResponse> Items { get; set; } = new();

    /// <summary>
    /// Total count of items.
    /// </summary>
    public int TotalCount { get; set; }
}

/// <summary>
/// Response containing programming language configuration details.
/// </summary>
public class ProgrammingLanguageConfigResponse
{
    /// <summary>
    /// Unique identifier.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Unique name of the programming language.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Display name shown to users.
    /// </summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>
    /// Whether this programming language is active.
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// Sort order for display (0-based).
    /// </summary>
    public int SortOrder { get; set; }

    /// <summary>
    /// Number of prompts using this language.
    /// </summary>
    public int UsageCount { get; set; }

    /// <summary>
    /// When this was created (UTC).
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// When this was last updated (UTC).
    /// </summary>
    public DateTime UpdatedAt { get; set; }
}

/// <summary>
/// Response containing a list of programming languages.
/// </summary>
public class ProgrammingLanguageConfigListResponse
{
    /// <summary>
    /// List of programming languages.
    /// </summary>
    public List<ProgrammingLanguageConfigResponse> Items { get; set; } = new();

    /// <summary>
    /// Total count of items.
    /// </summary>
    public int TotalCount { get; set; }
}
