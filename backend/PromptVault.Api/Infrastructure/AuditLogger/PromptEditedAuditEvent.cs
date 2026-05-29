namespace PromptVault.Api.Infrastructure.AuditLogger;

/// <summary>
/// Structured metadata for prompt edit audit events (Feature 1.4).
/// Serialized to MetadataJson when logged via IAuditLogger.
/// </summary>
public class PromptEditedAuditEvent
{
    public Guid PromptId { get; set; }
    public string? UserId { get; set; }
    public Guid? SessionId { get; set; }
    public List<string> ChangedFields { get; set; } = new();
    public bool HasUnsavedChangesWarning { get; set; }
    public string? IpAddress { get; set; }
}
