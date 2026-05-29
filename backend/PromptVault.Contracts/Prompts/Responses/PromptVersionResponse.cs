namespace PromptVault.Contracts.Prompts.Responses;

/// <summary>
/// Response DTO for prompt version history
/// </summary>
public class PromptVersionResponse
{
    /// <summary>
    /// Version unique identifier
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Parent prompt ID
    /// </summary>
    public Guid PromptId { get; set; }

    /// <summary>
    /// Sequential version number (1, 2, 3...)
    /// </summary>
    public int VersionNumber { get; set; }

    /// <summary>
    /// Prompt title at this version
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Description at this version
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Prompt content at this version
    /// </summary>
    public string PromptText { get; set; } = string.Empty;

    /// <summary>
    /// Prompt type at this version (optional)
    /// </summary>
    public string? PromptType { get; set; }

    /// <summary>
    /// Target AI models at this version (optional, returned as empty array if null)
    /// </summary>
    public string[] TargetModels { get; set; } = Array.Empty<string>();

    /// <summary>
    /// Programming/natural languages at this version (optional, returned as empty array if null)
    /// </summary>
    public string[] Languages { get; set; } = Array.Empty<string>();

    /// <summary>
    /// Use case tags at this version
    /// </summary>
    public string[] UseCaseTags { get; set; } = Array.Empty<string>();

    /// <summary>
    /// Content format at this version (PlainText or Markdown)
    /// SPEC-029: Rich Text &amp; Markdown Support
    /// </summary>
    public string ContentFormat { get; set; } = "PlainText";

    /// <summary>
    /// Session ID of the user who made this change
    /// </summary>
    public Guid? ChangedBySessionId { get; set; }

    /// <summary>
    /// Version creation timestamp (ISO 8601 format)
    /// </summary>
    public string CreatedAt { get; set; } = string.Empty;
}
