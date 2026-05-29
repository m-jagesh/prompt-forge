namespace PromptVault.Contracts.Versioning.Responses;

/// <summary>
/// Summary DTO for a prompt version (used in version history lists).
/// Contains essential fields for displaying version items.
/// </summary>
public class PromptVersionResponse
{
    /// <summary>
    /// Unique identifier for the version snapshot
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Version number (1-based, incremental)
    /// </summary>
    public int VersionNumber { get; set; }

    /// <summary>
    /// Title of the prompt at this version
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// UTC timestamp when this version was created
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Session ID of the user who made the change (nullable for backwards compatibility)
    /// </summary>
    public Guid? ChangedBySessionId { get; set; }

    /// <summary>
    /// Whether this version is archived (soft-deleted due to 50-version retention limit)
    /// </summary>
    public bool IsArchived { get; set; }

    /// <summary>
    /// Content format for this version (PlainText or Markdown).
    /// SPEC-029: Rich Text &amp; Markdown Support.
    /// </summary>
    public string ContentFormat { get; set; } = "PlainText";
}
