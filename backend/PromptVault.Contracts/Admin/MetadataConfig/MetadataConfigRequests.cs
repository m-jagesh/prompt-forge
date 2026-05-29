namespace PromptVault.Contracts.Admin.MetadataConfig;

/// <summary>
/// Request to create a new prompt type.
/// </summary>
public class CreatePromptTypeRequest
{
    /// <summary>
    /// Unique name of the prompt type (e.g., "Coding", "Writing").
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Display name shown to users.
    /// </summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>
    /// Optional icon emoji (e.g., "💻", "✍️").
    /// </summary>
    public string? IconEmoji { get; set; }
}

/// <summary>
/// Request to update an existing prompt type.
/// </summary>
public class UpdatePromptTypeRequest
{
    /// <summary>
    /// Display name shown to users.
    /// </summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>
    /// Optional icon emoji (e.g., "💻", "✍️").
    /// </summary>
    public string? IconEmoji { get; set; }

    /// <summary>
    /// Sort order for displaying prompt types (0-based).
    /// </summary>
    public int SortOrder { get; set; }
}

/// <summary>
/// Request to create a new AI model.
/// </summary>
public class CreateAiModelRequest
{
    /// <summary>
    /// Unique name of the AI model (e.g., "GPT-4", "Claude 3").
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Display name shown to users.
    /// </summary>
    public string DisplayName { get; set; } = string.Empty;
}

/// <summary>
/// Request to update an existing AI model.
/// </summary>
public class UpdateAiModelRequest
{
    /// <summary>
    /// Display name shown to users.
    /// </summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>
    /// Sort order for displaying AI models (0-based).
    /// </summary>
    public int SortOrder { get; set; }
}

/// <summary>
/// Request to create a new programming language.
/// </summary>
public class CreateProgrammingLanguageRequest
{
    /// <summary>
    /// Unique name of the programming language (e.g., "Python", "JavaScript").
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Display name shown to users.
    /// </summary>
    public string DisplayName { get; set; } = string.Empty;
}

/// <summary>
/// Request to update an existing programming language.
/// </summary>
public class UpdateProgrammingLanguageRequest
{
    /// <summary>
    /// Display name shown to users.
    /// </summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>
    /// Sort order for displaying programming languages (0-based).
    /// </summary>
    public int SortOrder { get; set; }
}

/// <summary>
/// Request to reorder metadata configuration items.
/// </summary>
public class ReorderMetadataRequest
{
    /// <summary>
    /// List of IDs in the new desired order.
    /// </summary>
    public List<Guid> Ids { get; set; } = new();
}
