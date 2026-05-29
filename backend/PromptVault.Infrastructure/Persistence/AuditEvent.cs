namespace PromptVault.Infrastructure.Persistence;

/// <summary>
/// Represents an audit log entry for tracking changes to entities.
/// Infrastructure concern for compliance and troubleshooting.
/// Migrated from Data.Entities.AuditEvent (Phase 3 cleanup).
/// </summary>
public class AuditEvent
{
    /// <summary>
    /// Primary key
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Type of event: "Create", "Update", "Delete", "View", etc.
    /// </summary>
    public string EventType { get; set; } = string.Empty;

    /// <summary>
    /// Type of entity being audited: "Prompt", "Comment", "Rating", etc.
    /// </summary>
    public string EntityType { get; set; } = string.Empty;

    /// <summary>
    /// ID of the entity being audited
    /// </summary>
    public Guid EntityId { get; set; }

    /// <summary>
    /// User ID of the actor (if authenticated)
    /// </summary>
    public string? UserId { get; set; }

    /// <summary>
    /// Session ID of the actor
    /// </summary>
    public Guid? SessionId { get; set; }

    /// <summary>
    /// JSON-serialized changes/details
    /// </summary>
    public string? Changes { get; set; }

    /// <summary>
    /// Additional metadata (JSON)
    /// </summary>
    public string? Metadata { get; set; }

    /// <summary>
    /// IP address of the actor
    /// </summary>
    public string? IpAddress { get; set; }

    /// <summary>
    /// User agent string
    /// </summary>
    public string? UserAgent { get; set; }

    /// <summary>
    /// When the event occurred
    /// </summary>
    public DateTime Timestamp { get; set; }

    /// <summary>
    /// Alias for Timestamp - when the event occurred
    /// </summary>
    public DateTime OccurredAt 
    { 
        get => Timestamp; 
        set => Timestamp = value; 
    }

    /// <summary>
    /// Optional prompt ID for prompt-related events
    /// </summary>
    public Guid? PromptId { get; set; }

    // Navigation properties
    public ApplicationUser? User { get; set; }
}
