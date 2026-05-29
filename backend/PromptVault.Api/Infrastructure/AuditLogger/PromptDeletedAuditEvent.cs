namespace PromptVault.Api.Infrastructure.AuditLogger;

/// <summary>
/// Structured metadata for prompt delete audit events (Feature 1.4).
/// Serialized to MetadataJson when logged via IAuditLogger.
/// </summary>
public class PromptDeletedAuditEvent
{
    public Guid PromptId { get; set; }
    public string? UserId { get; set; }
    public Guid? SessionId { get; set; }
    public int DeletedCommentsCount { get; set; }
    public int DeletedRatingsCount { get; set; }
    public int DeletedVotesCount { get; set; }
    public int DeletedBookmarksCount { get; set; }
    public string? IpAddress { get; set; }
}
