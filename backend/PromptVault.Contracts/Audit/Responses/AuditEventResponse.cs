namespace PromptVault.Contracts.Audit.Responses;

/// <summary>
/// Response for a single audit event.
/// </summary>
public class AuditEventResponse
{
    public Guid Id { get; set; } // Phase 3: Changed from long to Guid
    public DateTime OccurredAt { get; set; }
    public string EventType { get; set; } = string.Empty;
    public string? UserId { get; set; }
    public Guid? SessionId { get; set; }
    public Guid? PromptId { get; set; }
    public string? MetadataJson { get; set; }
    public string? IpAddress { get; set; }

    // Optional enriched fields
    public string? UserEmail { get; set; }
    public string? PromptTitle { get; set; }
}

/// <summary>
/// Paginated response for audit events list.
/// </summary>
public class AuditEventsListResponse
{
    public List<AuditEventResponse> Events { get; set; } = new();
    public PaginationMeta Pagination { get; set; } = new();
}

/// <summary>
/// Pagination metadata for audit events.
/// </summary>
public class PaginationMeta
{
    public int PageSize { get; set; }
    public Guid? NextCursor { get; set; } // Phase 3: Changed from long to Guid
    public bool HasMore { get; set; }
    public int TotalReturned { get; set; }
}
