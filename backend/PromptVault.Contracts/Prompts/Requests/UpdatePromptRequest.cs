using System.ComponentModel.DataAnnotations;

namespace PromptVault.Contracts.Prompts.Requests;

/// <summary>
/// Request DTO for updating an existing prompt
/// </summary>
public class UpdatePromptRequest
{
    /// <summary>
    /// Prompt title (required, 1-200 characters)
    /// </summary>
    [Required(ErrorMessage = "Title is required")]
    [StringLength(
        200,
        MinimumLength = 1,
        ErrorMessage = "Title must be between 1 and 200 characters"
    )]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Description (required, max 1000 characters)
    /// </summary>
    [Required(ErrorMessage = "Description is required")]
    [StringLength(1000, ErrorMessage = "Description must not exceed 1000 characters")]
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// The actual prompt content (required, minimum 10 characters)
    /// </summary>
    [Required(ErrorMessage = "Prompt text is required")]
    [MinLength(10, ErrorMessage = "Prompt text must be at least 10 characters")]
    public string PromptText { get; set; } = string.Empty;

    /// <summary>
    /// Type of prompt categorization (optional, e.g., Coding, Writing, Debugging)
    /// Can be set to null to clear the type
    /// </summary>
    [StringLength(50, ErrorMessage = "Prompt type must not exceed 50 characters")]
    public string? PromptType { get; set; }

    /// <summary>
    /// AI models this prompt targets (optional)
    /// Can be set to null to clear the models
    /// </summary>
    public string[]? TargetModels { get; set; }

    /// <summary>
    /// Programming/natural languages (optional)
    /// Can be set to null to clear the languages
    /// </summary>
    public string[]? Languages { get; set; }

    /// <summary>
    /// Use case tags for categorization (required, at least one)
    /// </summary>
    [Required(ErrorMessage = "Use case tags are required")]
    [MinLength(1, ErrorMessage = "At least one use case tag must be specified")]
    public string[] UseCaseTags { get; set; } = Array.Empty<string>();

    /// <summary>
    /// Content format type (optional, only update if changed).
    /// Determines how the prompt text should be rendered.
    /// SPEC-029: Rich Text &amp; Markdown Support.
    /// </summary>
    public string? ContentFormat { get; set; }
}
