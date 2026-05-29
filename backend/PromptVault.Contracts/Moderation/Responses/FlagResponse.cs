namespace PromptVault.Contracts.Moderation.Responses;

/// <summary>
/// Response model for a moderation flag
/// </summary>
public class FlagResponse
{
    /// <summary>
    /// Unique identifier for the flag
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Type of content being flagged: "prompt" or "comment"
    /// </summary>
    public string TargetType { get; set; } = string.Empty;

    /// <summary>
    /// ID of the flagged prompt or comment
    /// </summary>
    public Guid TargetId { get; set; }

    /// <summary>
    /// Username of the user who reported this flag
    /// </summary>
    public string ReportedBy { get; set; } = string.Empty;

    /// <summary>
    /// Reason for the flag: Spam, OffensiveLanguage, CopyrightInfringement, MisleadingInformation, Other
    /// </summary>
    public string Reason { get; set; } = string.Empty;

    /// <summary>
    /// Optional additional context provided by the reporter
    /// </summary>
    public string? Details { get; set; }

    /// <summary>
    /// Current status: pending, resolved, dismissed, content_deleted
    /// </summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// Username of the admin/moderator who reviewed the flag (if reviewed)
    /// </summary>
    public string? ReviewedBy { get; set; }

    /// <summary>
    /// Timestamp when the flag was reviewed (if reviewed)
    /// </summary>
    public DateTime? ReviewedAt { get; set; }

    /// <summary>
    /// Admin/moderator notes regarding the resolution
    /// </summary>
    public string? ResolutionNotes { get; set; }

    /// <summary>
    /// Timestamp when the flag was created
    /// </summary>
    public DateTime CreatedAt { get; set; }
}
