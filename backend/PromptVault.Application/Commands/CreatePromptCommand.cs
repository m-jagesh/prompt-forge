namespace PromptVault.Application.Commands;

/// <summary>
/// Command for creating a new prompt.
/// </summary>
public sealed class CreatePromptCommand
{
    /// <summary>
    /// The title of the prompt (max 200 characters).
    /// </summary>
    public required string Title { get; init; }

    /// <summary>
    /// The prompt text content.
    /// </summary>
    public required string PromptText { get; init; }

    /// <summary>
    /// Optional description (max 1000 characters).
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Optional metadata for classification.
    /// </summary>
    public PromptMetadataDto? Metadata { get; init; }

    /// <summary>
    /// Session ID of the creator (for anonymous prompts).
    /// </summary>
    public string? AuthorSessionId { get; init; }

    /// <summary>
    /// User ID of the creator (for authenticated prompts).
    /// </summary>
    public string? OwnerUserId { get; init; }

    /// <summary>
    /// Display name of the owner (for authenticated prompts).
    /// </summary>
    public string? OwnerName { get; init; }

    /// <summary>
    /// Email address of the owner (for authenticated prompts).
    /// </summary>
    public string? OwnerEmail { get; init; }

    /// <summary>
    /// Content format type (optional, defaults to PlainText).
    /// SPEC-029: Rich Text & Markdown Support.
    /// </summary>
    public string? ContentFormat { get; init; }
}

/// <summary>
/// Metadata DTO for prompt classification.
/// </summary>
public sealed class PromptMetadataDto
{
    public string? PromptType { get; init; }
    public List<string>? TargetModels { get; init; }
    public List<string>? Languages { get; init; }
    public List<string>? UseCaseTags { get; init; }
}
