namespace PromptVault.Application.Commands;

/// <summary>
/// Command for updating an existing prompt.
/// </summary>
public sealed class UpdatePromptCommand
{
    /// <summary>
    /// The ID of the prompt to update.
    /// </summary>
    public required Guid PromptId { get; init; }

    /// <summary>
    /// The new title (max 200 characters).
    /// </summary>
    public required string Title { get; init; }

    /// <summary>
    /// The new prompt text content.
    /// </summary>
    public required string PromptText { get; init; }

    /// <summary>
    /// Optional new description (max 1000 characters).
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Optional new metadata.
    /// </summary>
    public PromptMetadataDto? Metadata { get; init; }

    /// <summary>
    /// Whether this is a major change (for versioning).
    /// </summary>
    public bool IsMajorChange { get; init; }

    /// <summary>
    /// Session ID of the requester (for ownership verification).
    /// </summary>
    public string? RequestorSessionId { get; init; }

    /// <summary>
    /// User ID of the requester (for ownership verification).
    /// </summary>
    public string? RequestorUserId { get; init; }

    /// <summary>
    /// Content format type (optional, only update if changed).
    /// SPEC-029: Rich Text & Markdown Support.
    /// </summary>
    public string? ContentFormat { get; init; }
}
