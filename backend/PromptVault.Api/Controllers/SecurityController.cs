using System.Security.Claims;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PromptVault.Contracts.Admin.Requests;
using PromptVault.Contracts.Admin.Responses;
using PromptVault.Infrastructure.Services;

namespace PromptVault.Api.Controllers;

/// <summary>
/// Controller for security management operations (Admin only)
/// </summary>
[ApiController]
[Route("api/v2/admin/security")]
[Authorize(Policy = "AdminOnly")]
[Produces("application/json")]
[Tags("Admin - Security")]
public class SecurityController : ControllerBase
{
    private readonly ISecurityService _securityService;
    private readonly ILogger<SecurityController> _logger;
    private readonly IAntiforgery _antiforgery;
    private readonly ISecurityEventService _securityEventService;

    public SecurityController(
        ISecurityService securityService,
        ILogger<SecurityController> logger,
        IAntiforgery antiforgery,
        ISecurityEventService securityEventService)
    {
        _securityService = securityService;
        _logger = logger;
        _antiforgery = antiforgery;
        _securityEventService = securityEventService;
    }

    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new UnauthorizedAccessException("User ID not found");

    // ============= CSRF PROTECTION (FEATURE_027) =============

    /// <summary>
    /// Get CSRF token for form submissions
    /// FEATURE_027: CSRF Protection
    /// </summary>
    [HttpGet("csrf-token")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    public IActionResult GetCsrfToken()
    {
        var tokens = _antiforgery.GetAndStoreTokens(HttpContext);

        // Set cookie for token validation
        Response.Cookies.Append(
            "XSRF-TOKEN",
            tokens.RequestToken!,
            new CookieOptions
            {
                HttpOnly = false, // Allow JavaScript to read
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddHours(1)
            }
        );

        return Ok(new
        {
            token = tokens.RequestToken,
            headerName = "X-CSRF-TOKEN"
        });
    }

    // ============= SECURITY EVENT METRICS (FEATURE_027) =============

    /// <summary>
    /// Get security event metrics (Admin only)
    /// FEATURE_027: Security Monitoring
    /// </summary>
    [HttpGet("events/metrics")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSecurityEventMetrics(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken = default)
    {
        var fromDate = from ?? DateTime.UtcNow.AddDays(-7);
        var toDate = to ?? DateTime.UtcNow;

        // Get suspicious events
        var suspiciousEvents = await _securityEventService.GetSuspiciousEventsAsync(
            fromDate,
            toDate,
            cancellationToken);

        // Get failed login counts
        var failedLoginCount = await _securityEventService.CountFailedLoginsAsync(
            null, // All users
            null, // All IPs
            toDate - fromDate,
            cancellationToken);

        return Ok(new
        {
            period = new { from = fromDate, to = toDate },
            metrics = new
            {
                suspiciousEventCount = suspiciousEvents.Count,
                failedLoginCount = failedLoginCount,
                topSuspiciousEvents = suspiciousEvents
                    .GroupBy(e => e.EventType)
                    .Select(g => new { eventType = g.Key.ToString(), count = g.Count() })
                    .OrderByDescending(x => x.count)
                    .Take(10),
                recentSuspiciousActivity = suspiciousEvents
                    .OrderByDescending(e => e.CreatedAt)
                    .Take(20)
                    .Select(e => new
                    {
                        id = e.Id,
                        eventType = e.EventType.ToString(),
                        userId = e.UserId,
                        ipAddress = e.IpAddress,
                        severity = e.Severity.ToString(),
                        createdAt = e.CreatedAt,
                        details = e.Details
                    })
            }
        });
    }

    /// <summary>
    /// Get security events for a specific user (Admin only)
    /// FEATURE_027: Security Monitoring
    /// </summary>
    [HttpGet("events/user/{userId}")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetUserSecurityEvents(
        string userId,
        [FromQuery] int limit = 50,
        CancellationToken cancellationToken = default)
    {
        var events = await _securityEventService.GetUserEventsAsync(
            userId,
            limit,
            cancellationToken);

        return Ok(new
        {
            userId,
            eventCount = events.Count,
            events = events.Select(e => new
            {
                id = e.Id,
                eventType = e.EventType.ToString(),
                ipAddress = e.IpAddress,
                userAgent = e.UserAgent,
                severity = e.Severity.ToString(),
                isSuspicious = e.IsSuspicious,
                createdAt = e.CreatedAt,
                details = e.Details
            })
        });
    }

    // ============= IP BLOCKING =============

    /// <summary>
    /// Get all IP blocks
    /// </summary>
    [HttpGet("ip-blocks")]
    [ProducesResponseType(typeof(IpBlocksResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<IpBlocksResponse>> GetIpBlocks(
        [FromQuery] bool? activeOnly = null,
        CancellationToken cancellationToken = default)
    {
        var blocks = await _securityService.GetAllIpBlocksAsync(activeOnly, cancellationToken);

        return Ok(new IpBlocksResponse
        {
            Blocks = blocks.Select(b => new IpBlockResponse
            {
                Id = b.Id,
                IpAddress = b.IpAddress,
                Reason = b.Reason,
                IsActive = b.IsActive,
                BlockType = b.BlockType,
                CreatedAt = b.CreatedAt,
                ExpiresAt = b.ExpiresAt,
                CreatedBy = b.CreatedBy,
                CreatedByName = b.CreatedByUser?.Email,
                LastTriggeredAt = b.LastTriggeredAt,
                TriggerCount = b.TriggerCount
            }).ToList(),
            TotalCount = blocks.Count,
            ActiveCount = blocks.Count(b => b.IsActive && (b.ExpiresAt == null || b.ExpiresAt > DateTime.UtcNow))
        });
    }

    /// <summary>
    /// Get a specific IP block
    /// </summary>
    [HttpGet("ip-blocks/{id}")]
    [ProducesResponseType(typeof(IpBlockResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IpBlockResponse>> GetIpBlock(
        int id,
        CancellationToken cancellationToken = default)
    {
        var block = await _securityService.GetIpBlockAsync(id, cancellationToken);
        if (block == null)
            return NotFound(new ProblemDetails
            {
                Type = "/errors/not-found",
                Title = "Not Found",
                Status = StatusCodes.Status404NotFound,
                Detail = "IP block not found",
                Instance = HttpContext.Request.Path
            });

        return Ok(new IpBlockResponse
        {
            Id = block.Id,
            IpAddress = block.IpAddress,
            Reason = block.Reason,
            IsActive = block.IsActive,
            BlockType = block.BlockType,
            CreatedAt = block.CreatedAt,
            ExpiresAt = block.ExpiresAt,
            CreatedBy = block.CreatedBy,
            CreatedByName = block.CreatedByUser?.Email,
            LastTriggeredAt = block.LastTriggeredAt,
            TriggerCount = block.TriggerCount
        });
    }

    /// <summary>
    /// Create a new IP block
    /// </summary>
    [HttpPost("ip-blocks")]
    [ProducesResponseType(typeof(IpBlockResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IpBlockResponse>> CreateIpBlock(
        [FromBody] CreateIpBlockRequest request,
        CancellationToken cancellationToken = default)
    {
        var userId = GetUserId();

        var block = await _securityService.AddIpBlockAsync(
            request.IpAddress,
            request.Reason,
            userId,
            request.ExpiresAt,
            cancellationToken);

        _logger.LogInformation("Admin {UserId} blocked IP {IpAddress}", userId, request.IpAddress);

        var ipBlockResponse = new IpBlockResponse
        {
            Id = block.Id,
            IpAddress = block.IpAddress,
            Reason = block.Reason,
            IsActive = block.IsActive,
            BlockType = block.BlockType,
            CreatedAt = block.CreatedAt,
            ExpiresAt = block.ExpiresAt,
            CreatedBy = block.CreatedBy,
            TriggerCount = block.TriggerCount
        };

        var locationUri = Url.Action(nameof(GetIpBlock), new { id = block.Id });
        return Created(locationUri, ipBlockResponse);
    }

    /// <summary>
    /// Update an IP block
    /// </summary>
    [HttpPut("ip-blocks/{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> UpdateIpBlock(
        int id,
        [FromBody] UpdateIpBlockRequest request,
        CancellationToken cancellationToken = default)
    {
        var success = await _securityService.UpdateIpBlockAsync(
            id,
            request.IsActive,
            request.Reason,
            request.ExpiresAt,
            cancellationToken);

        if (!success)
            return NotFound(new ProblemDetails
            {
                Type = "/errors/not-found",
                Title = "Not Found",
                Status = StatusCodes.Status404NotFound,
                Detail = "IP block not found",
                Instance = HttpContext.Request.Path
            });

        _logger.LogInformation("Admin {UserId} updated IP block {BlockId}", GetUserId(), id);
        return NoContent();
    }

    /// <summary>
    /// Delete an IP block
    /// </summary>
    [HttpDelete("ip-blocks/{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> DeleteIpBlock(
        int id,
        CancellationToken cancellationToken = default)
    {
        var success = await _securityService.RemoveIpBlockAsync(id, cancellationToken);

        if (!success)
            return NotFound(new ProblemDetails
            {
                Type = "/errors/not-found",
                Title = "Not Found",
                Status = StatusCodes.Status404NotFound,
                Detail = "IP block not found",
                Instance = HttpContext.Request.Path
            });

        _logger.LogInformation("Admin {UserId} removed IP block {BlockId}", GetUserId(), id);
        return NoContent();
    }

    /// <summary>
    /// Check if an IP is blocked
    /// </summary>
    [HttpGet("ip-blocks/check/{ipAddress}")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    public async Task<ActionResult> CheckIpBlock(
        string ipAddress,
        CancellationToken cancellationToken = default)
    {
        var isBlocked = await _securityService.IsIpBlockedAsync(ipAddress, cancellationToken);
        return Ok(new { ipAddress, isBlocked });
    }

    // ============= SECURITY ALERTS =============

    /// <summary>
    /// Get all security alerts
    /// </summary>
    [HttpGet("alerts")]
    [ProducesResponseType(typeof(SecurityAlertsResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<SecurityAlertsResponse>> GetAlerts(
        [FromQuery] string? alertType = null,
        [FromQuery] string? severity = null,
        [FromQuery] bool? isReviewed = null,
        [FromQuery] int? limit = null,
        CancellationToken cancellationToken = default)
    {
        var alerts = await _securityService.GetAlertsAsync(
            alertType,
            severity,
            isReviewed,
            limit,
            cancellationToken);

        return Ok(new SecurityAlertsResponse
        {
            Alerts = alerts.Select(a => new SecurityAlertResponse
            {
                Id = a.Id,
                AlertType = a.AlertType,
                Severity = a.Severity,
                Message = a.Message,
                IpAddress = a.IpAddress,
                UserId = a.UserId,
                UserEmail = a.User?.Email,
                UserAgent = a.UserAgent,
                RequestPath = a.RequestPath,
                Metadata = a.Metadata,
                CreatedAt = a.CreatedAt,
                IsReviewed = a.IsReviewed,
                ReviewedBy = a.ReviewedBy,
                ReviewedByName = a.ReviewedByUser?.Email,
                ReviewedAt = a.ReviewedAt,
                ReviewNotes = a.ReviewNotes
            }).ToList(),
            TotalCount = alerts.Count,
            UnreviewedCount = alerts.Count(a => !a.IsReviewed),
            CriticalCount = alerts.Count(a => a.Severity == "Critical" && !a.IsReviewed)
        });
    }

    /// <summary>
    /// Get a specific security alert
    /// </summary>
    [HttpGet("alerts/{id}")]
    [ProducesResponseType(typeof(SecurityAlertResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SecurityAlertResponse>> GetAlert(
        int id,
        CancellationToken cancellationToken = default)
    {
        var alert = await _securityService.GetAlertAsync(id, cancellationToken);
        if (alert == null)
            return NotFound(new ProblemDetails
            {
                Type = "/errors/not-found",
                Title = "Not Found",
                Status = StatusCodes.Status404NotFound,
                Detail = "Security alert not found",
                Instance = HttpContext.Request.Path
            });

        return Ok(new SecurityAlertResponse
        {
            Id = alert.Id,
            AlertType = alert.AlertType,
            Severity = alert.Severity,
            Message = alert.Message,
            IpAddress = alert.IpAddress,
            UserId = alert.UserId,
            UserEmail = alert.User?.Email,
            UserAgent = alert.UserAgent,
            RequestPath = alert.RequestPath,
            Metadata = alert.Metadata,
            CreatedAt = alert.CreatedAt,
            IsReviewed = alert.IsReviewed,
            ReviewedBy = alert.ReviewedBy,
            ReviewedByName = alert.ReviewedByUser?.Email,
            ReviewedAt = alert.ReviewedAt,
            ReviewNotes = alert.ReviewNotes
        });
    }

    /// <summary>
    /// Review a security alert
    /// </summary>
    [HttpPut("alerts/{id}/review")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> ReviewAlert(
        int id,
        [FromBody] ReviewSecurityAlertRequest request,
        CancellationToken cancellationToken = default)
    {
        var userId = GetUserId();

        var success = await _securityService.ReviewAlertAsync(
            id,
            userId,
            request.ReviewNotes,
            cancellationToken);

        if (!success)
            return NotFound(new { message = "Security alert not found" });

        _logger.LogInformation("Admin {UserId} reviewed security alert {AlertId}", userId, id);
        return NoContent();
    }

    // ============= STATISTICS =============

    /// <summary>
    /// Get security statistics
    /// </summary>
    [HttpGet("stats")]
    [ProducesResponseType(typeof(Dictionary<string, int>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Dictionary<string, int>>> GetStats(
        CancellationToken cancellationToken = default)
    {
        var stats = await _securityService.GetSecurityStatsAsync(cancellationToken);
        return Ok(stats);
    }

    /// <summary>
    /// Get failed login statistics
    /// </summary>
    [HttpGet("failed-logins")]
    [ProducesResponseType(typeof(FailedLoginStatsResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<FailedLoginStatsResponse>> GetFailedLoginStats(
        [FromQuery] int hours = 24,
        CancellationToken cancellationToken = default)
    {
        var window = TimeSpan.FromHours(hours);

        // Get all failed login alerts within the window
        var failedLogins = await _securityService.GetAlertsAsync(
            alertType: "FailedLogin",
            limit: 1000,
            cancellationToken: cancellationToken);

        var windowStart = DateTime.UtcNow - window;
        var recentLogins = failedLogins.Where(a => a.CreatedAt >= windowStart).ToList();

        // Group by IP
        var byIp = recentLogins
            .Where(a => !string.IsNullOrEmpty(a.IpAddress))
            .GroupBy(a => a.IpAddress!)
            .Select(g => new FailedLoginByIpResponse
            {
                IpAddress = g.Key,
                FailedAttempts = g.Count(),
                LastAttempt = g.Max(a => a.CreatedAt)
            })
            .OrderByDescending(x => x.FailedAttempts)
            .Take(10)
            .ToList();

        // Group by User
        var byUser = recentLogins
            .Where(a => !string.IsNullOrEmpty(a.UserId))
            .GroupBy(a => a.UserId!)
            .Select(g => new FailedLoginByUserResponse
            {
                UserId = g.Key,
                Email = g.First().User?.Email ?? "Unknown",
                FailedAttempts = g.Count(),
                LastAttempt = g.Max(a => a.CreatedAt)
            })
            .OrderByDescending(x => x.FailedAttempts)
            .Take(10)
            .ToList();

        return Ok(new FailedLoginStatsResponse
        {
            TotalFailedLogins = recentLogins.Count,
            UniqueIpAddresses = recentLogins.Select(a => a.IpAddress).Distinct().Count(),
            UniqueUsers = recentLogins.Select(a => a.UserId).Where(u => u != null).Distinct().Count(),
            TopFailedIps = byIp,
            TopFailedUsers = byUser
        });
    }
}
