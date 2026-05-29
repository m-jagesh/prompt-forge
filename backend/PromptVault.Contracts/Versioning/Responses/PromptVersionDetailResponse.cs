namespace PromptVault.Contracts.Versioning.Responses;

/// <summary>
/// Detailed DTO for a single prompt version (includes full content for restore/diff views).
/// Inherits from PromptVersionResponse and adds complete prompt content fields.
/// </summary>
public class PromptVersionDetailResponse : PromptVersionResponse
{
    /// <summary>
    /// Description of the prompt at this version (nullable)
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Full prompt text/template at this version
    /// </summary>
    public string PromptText { get; set; } = string.Empty;

    /// <summary>
    /// Target AI models for this prompt (e.g., ["gpt-4", "claude-3"])
    /// </summary>
    public string[] TargetModels { get; set; } = Array.Empty<string>();

    /// <summary>
    /// Programming/natural languages used (e.g., ["Python", "English"])
    /// </summary>
    public string[] Languages { get; set; } = Array.Empty<string>();

    /// <summary>
    /// Optional prompt type categorization (e.g., "code-generation", "text-rewrite")
    /// </summary>
    public string? PromptType { get; set; }

    /// <summary>
    /// Use case tags for categorization (e.g., ["api-docs", "testing"])
    /// </summary>
    public string[] UseCaseTags { get; set; } = Array.Empty<string>();

    // ContentFormat inherited from PromptVersionResponse
}
