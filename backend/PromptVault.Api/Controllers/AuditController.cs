using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PromptVault.Contracts.Audit.Responses;
using PromptVault.Infrastructure.Persistence; // Phase 3: Use Infrastructure DbContext

namespace PromptVault.Api.Controllers;

/// <summary>
/// Controller for audit event queries.
/// Admin and Moderator access for compliance and troubleshooting.
/// </summary>
[ApiController]
[Route("api/v2/[controller]")]
[Authorize(Roles = "Admin,Moderator")]
public class AuditController : ControllerBase
{
    private readonly PromptVaultDbContext _db;
    private readonly ILogger<AuditController> _logger;

    public AuditController(PromptVaultDbContext db, ILogger<AuditController> logger)
    {
        _db = db;
        _logger = logger;
    }

    /// <summary>
    /// Get paginated audit events with optional filtering.
    /// </summary>
    /// <param name="cursor">Cursor for pagination (ID of last item from previous page)</param>
    /// <param name="pageSize">Number of items per page (default 50, max 200)</param>
    /// <param name="eventType">Filter by event type (e.g., 'auth.login.success')</param>
    /// <param name="userId">Filter by user ID</param>
    /// <param name="sessionId">Filter by session ID (correlation ID)</param>
    /// <param name="startDate">Filter events after this date (ISO 8601)</param>
    /// <param name="endDate">Filter events before this date (ISO 8601)</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Paginated list of audit events</returns>
    [HttpGet]
    [ProducesResponseType(typeof(AuditEventsListResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetAuditEvents(
        [FromQuery] Guid? cursor = null, // Phase 3: Changed from long to Guid
        [FromQuery] int pageSize = 50,
        [FromQuery] string? eventType = null,
        [FromQuery] string? userId = null,
        [FromQuery] Guid? sessionId = null,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        CancellationToken ct = default
    )
    {
        // Validate page size
        if (pageSize < 1 || pageSize > 200)
        {
            return BadRequest(new ProblemDetails { Type = "/errors/validation", Title = "Validation Error", Status = StatusCodes.Status400BadRequest, Detail = "Page size must be between 1 and 200", Instance = HttpContext.Request.Path });
        }

        // Build query
        var query = _db.AuditEvents.AsNoTracking();

        // Apply filters
        if (cursor.HasValue)
        {
            query = query.Where(e => e.Id < cursor.Value);
        }

        if (!string.IsNullOrWhiteSpace(eventType))
        {
            query = query.Where(e => e.EventType == eventType);
        }

        if (!string.IsNullOrWhiteSpace(userId))
        {
            query = query.Where(e => e.UserId == userId);
        }

        if (sessionId.HasValue)
        {
            query = query.Where(e => e.SessionId == sessionId.Value);
        }

        if (startDate.HasValue)
        {
            query = query.Where(e => e.OccurredAt >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(e => e.OccurredAt <= endDate.Value);
        }

        // Order by ID descending (newest first) and take page size + 1 to check for more
        var events = await query
            .OrderByDescending(e => e.Id)
            .Take(pageSize + 1)
            .Include(e => e.User)
            .ToListAsync(ct);

        // Check if there are more results
        var hasMore = events.Count > pageSize;
        var eventsToReturn = hasMore ? events.Take(pageSize).ToList() : events;

        // Map to response
        var response = new AuditEventsListResponse
        {
            Events = eventsToReturn
                .Select(e => new AuditEventResponse
                {
                    Id = e.Id,
                    OccurredAt = e.OccurredAt,
                    EventType = e.EventType,
                    UserId = e.UserId,
                    SessionId = e.SessionId,
                    PromptId = e.PromptId,
                    MetadataJson = e.Metadata, // Phase 3: Fixed property name
                    IpAddress = e.IpAddress,
                    UserEmail = e.User?.Email,
                    PromptTitle = null, // Prompt navigation removed (would need separate query)
                })
                .ToList(),
            Pagination = new PaginationMeta
            {
                PageSize = pageSize,
                NextCursor = hasMore ? eventsToReturn.Last().Id : null,
                HasMore = hasMore,
                TotalReturned = eventsToReturn.Count,
            },
        };

        _logger.LogInformation(
            "Admin {AdminId} queried audit events: filters=[eventType:{EventType}, userId:{UserId}, sessionId:{SessionId}, date:{StartDate} to {EndDate}], returned {Count} events",
            User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value,
            eventType ?? "none",
            userId ?? "none",
            sessionId?.ToString() ?? "none",
            startDate?.ToString("yyyy-MM-dd") ?? "none",
            endDate?.ToString("yyyy-MM-dd") ?? "none",
            response.Events.Count
        );

        return Ok(response);
    }

    /// <summary>
    /// Get audit event statistics (event type counts).
    /// </summary>
    /// <param name="startDate">Start date for statistics</param>
    /// <param name="endDate">End date for statistics</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Event type statistics</returns>
    [HttpGet("stats")]
    [ProducesResponseType(typeof(Dictionary<string, int>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetAuditStats(
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        CancellationToken ct = default
    )
    {
        var query = _db.AuditEvents.AsNoTracking();

        if (startDate.HasValue)
        {
            query = query.Where(e => e.OccurredAt >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(e => e.OccurredAt <= endDate.Value);
        }

        var stats = await query
            .GroupBy(e => e.EventType)
            .Select(g => new { EventType = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.EventType, x => x.Count, ct);

        _logger.LogInformation(
            "Admin {AdminId} queried audit stats: {EventTypeCount} event types",
            User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value,
            stats.Count
        );

        return Ok(stats);
    }

    /// <summary>
    /// Export audit events to CSV format with optional filtering.
    /// </summary>
    /// <param name="eventType">Filter by event type</param>
    /// <param name="userId">Filter by user ID</param>
    /// <param name="sessionId">Filter by session ID (correlation ID)</param>
    /// <param name="startDate">Filter events after this date</param>
    /// <param name="endDate">Filter events before this date</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>CSV file with audit events</returns>
    [HttpGet("export")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ExportAuditEvents(
        [FromQuery] string? eventType = null,
        [FromQuery] string? userId = null,
        [FromQuery] Guid? sessionId = null,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        CancellationToken ct = default
    )
    {
        // Build query
        var query = _db.AuditEvents.AsNoTracking();

        // Apply filters
        if (!string.IsNullOrWhiteSpace(eventType))
        {
            query = query.Where(e => e.EventType == eventType);
        }

        if (!string.IsNullOrWhiteSpace(userId))
        {
            query = query.Where(e => e.UserId == userId);
        }

        if (sessionId.HasValue)
        {
            query = query.Where(e => e.SessionId == sessionId.Value);
        }

        if (startDate.HasValue)
        {
            query = query.Where(e => e.OccurredAt >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(e => e.OccurredAt <= endDate.Value);
        }

        // Order by timestamp descending and include user info
        var events = await query
            .OrderByDescending(e => e.OccurredAt)
            .Include(e => e.User)
            .ToListAsync(ct);

        // Generate CSV content
        var csv = new System.Text.StringBuilder();

        // CSV Header
        csv.AppendLine("Id,OccurredAt,EventType,UserId,UserEmail,SessionId,PromptId,EntityType,EntityId,IpAddress,UserAgent,Metadata");

        // CSV Rows
        foreach (var evt in events)
        {
            csv.AppendLine(string.Join(",",
                EscapeCsvField(evt.Id.ToString()),
                EscapeCsvField(evt.OccurredAt.ToString("O")), // ISO 8601
                EscapeCsvField(evt.EventType),
                EscapeCsvField(evt.UserId ?? ""),
                EscapeCsvField(evt.User?.Email ?? ""),
                EscapeCsvField(evt.SessionId?.ToString() ?? ""),
                EscapeCsvField(evt.PromptId?.ToString() ?? ""),
                EscapeCsvField(evt.EntityType ?? ""),
                EscapeCsvField(evt.EntityId.ToString()),
                EscapeCsvField(evt.IpAddress ?? ""),
                EscapeCsvField(evt.UserAgent ?? ""),
                EscapeCsvField(evt.Metadata ?? "")
            ));
        }

        var fileName = $"audit-events-{DateTime.UtcNow:yyyyMMdd-HHmmss}.csv";
        var bytes = System.Text.Encoding.UTF8.GetBytes(csv.ToString());

        _logger.LogInformation(
            "Admin {AdminId} exported {Count} audit events to CSV: filters=[eventType:{EventType}, userId:{UserId}, sessionId:{SessionId}, date:{StartDate} to {EndDate}]",
            User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value,
            events.Count,
            eventType ?? "none",
            userId ?? "none",
            sessionId?.ToString() ?? "none",
            startDate?.ToString("yyyy-MM-dd") ?? "none",
            endDate?.ToString("yyyy-MM-dd") ?? "none"
        );

        return File(bytes, "text/csv", fileName);
    }

    /// <summary>
    /// Escape CSV field to handle commas, quotes, and newlines.
    /// </summary>
    private static string EscapeCsvField(string field)
    {
        if (string.IsNullOrEmpty(field))
            return "";

        // If field contains comma, quote, or newline, wrap in quotes and escape internal quotes
        if (field.Contains(',') || field.Contains('"') || field.Contains('\n') || field.Contains('\r'))
        {
            return $"\"{field.Replace("\"", "\"\"")}\"";
        }

        return field;
    }
}
