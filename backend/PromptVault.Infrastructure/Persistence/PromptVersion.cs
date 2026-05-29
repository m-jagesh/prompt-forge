namespace PromptVault.Infrastructure.Persistence;

/// <summary>
/// Represents a historical version snapshot of a prompt.
/// Infrastructure concern for version tracking and archival.
/// Migrated from Data.Entities.PromptVersion (Phase 3 cleanup).
/// SPEC-029: Tracks content format changes.
/// </summary>
public class PromptVersion
{
    public Guid Id { get; set; }
    public Guid PromptId { get; set; }
    public int VersionNumber { get; set; }
    public string Title { get; set; } = string.Empty;
    public string PromptText { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string TargetModels { get; set; } = string.Empty; // JSON
    public string Languages { get; set; } = string.Empty; // JSON
    public string? PromptType { get; set; }
    public string UseCaseTags { get; set; } = string.Empty; // JSON

    /// <summary>
    /// Content format for this version (PlainText or Markdown).
    /// SPEC-029: Rich Text & Markdown Support.
    /// </summary>
    public string ContentFormat { get; set; } = "PlainText";

    public Guid? ChangedBySessionId { get; set; }
    public bool IsMajorChange { get; set; }
    public string? ChangeDescription { get; set; }
    public DateTime? ArchivedAt { get; set; }
    public DateTime CreatedAt { get; set; }
}
