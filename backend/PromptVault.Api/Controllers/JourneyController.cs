using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using PromptVault.Api.Hubs;
using PromptVault.Contracts.JourneyTracking;
using PromptVault.Contracts.JourneyTracking.Responses;
using PromptVault.Infrastructure.Services;
using CleanupResultResponse = PromptVault.Contracts.JourneyTracking.Responses.CleanupResultResponse;
using CleanupStatusResponse = PromptVault.Contracts.JourneyTracking.Responses.CleanupStatusResponse;
using FunnelAnalysisResponse = PromptVault.Contracts.JourneyTracking.Responses.FunnelAnalysisResponse;
using FunnelDefinition = PromptVault.Contracts.JourneyTracking.Responses.FunnelDefinition;
using PathAnalysisResponse = PromptVault.Contracts.JourneyTracking.Responses.PathAnalysisResponse;
using SankeyDiagramResponse = PromptVault.Contracts.JourneyTracking.Responses.SankeyDiagramResponse;
using SessionMetricsResponse = PromptVault.Contracts.JourneyTracking.Responses.SessionMetricsResponse;

namespace PromptVault.Api.Controllers;

/// <summary>
/// Controller for user journey tracking
/// v1.5: User Journey Tracking (Nov 8, 2025)
/// </summary>
[ApiController]
[Route("api/v2/journeys")]
public class JourneyController : ControllerBase
{
    private readonly JourneyTrackingService _journeyService;
    private readonly FunnelAnalysisService _funnelService;
    private readonly PathAnalysisService _pathService;
    private readonly JourneyDataRetentionService _retentionService;
    private readonly IHubContext<JourneyHub> _hubContext;
    private readonly ILogger<JourneyController> _logger;

    public JourneyController(
        JourneyTrackingService journeyService,
        FunnelAnalysisService funnelService,
        PathAnalysisService pathService,
        JourneyDataRetentionService retentionService,
        IHubContext<JourneyHub> hubContext,
        ILogger<JourneyController> logger)
    {
        _journeyService = journeyService;
        _funnelService = funnelService;
        _pathService = pathService;
        _retentionService = retentionService;
        _hubContext = hubContext;
        _logger = logger;
    }

    /// <summary>
    /// Track a user journey event
    /// </summary>
    /// <remarks>
    /// Public endpoint - no authentication required
    /// Automatically manages session tracking via cookie
    /// </remarks>
    [HttpPost("track")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(JourneyEventResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> TrackEvent([FromBody] TrackEventRequest request)
    {
        try
        {
            // Get or create session ID from cookie
            var sessionId = GetOrCreateSessionId();

            // Get user ID if authenticated
            var userId = User.Identity?.IsAuthenticated == true
                ? User.FindFirstValue(ClaimTypes.NameIdentifier)
                : null;

            // Track the event
            var journeyEvent = await _journeyService.TrackEventAsync(
                sessionId,
                userId,
                request.EventType,
                request.PagePath,
                request.Action,
                request.Metadata,
                request.DurationMs,
                request.ReferrerUrl);

            var response = new JourneyEventResponse
            {
                Id = journeyEvent.Id,
                SessionId = journeyEvent.SessionId,
                UserId = journeyEvent.UserId,
                EventType = journeyEvent.EventType,
                PagePath = journeyEvent.PagePath,
                Action = journeyEvent.Action,
                Metadata = journeyEvent.Metadata,
                DurationMs = journeyEvent.DurationMs,
                ReferrerUrl = journeyEvent.ReferrerUrl,
                Timestamp = journeyEvent.Timestamp
            };

            // Broadcast to connected admins via SignalR (fire and forget)
            _ = _hubContext.Clients.All.SendAsync("ReceiveEvent", response);

            var locationUri = Url.Action(nameof(GetSessionEvents), new { sessionId });
            return Created(locationUri, response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error tracking journey event");
            return BadRequest(new ProblemDetails
            {
                Type = "/errors/validation",
                Title = "Tracking Failed",
                Status = StatusCodes.Status400BadRequest,
                Detail = "Failed to track event",
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Get events for current session
    /// </summary>
    [HttpGet("session")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(List<JourneyEventResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSessionEvents()
    {
        var sessionId = Request.Cookies["pv_session"];
        if (string.IsNullOrEmpty(sessionId))
            return Ok(new List<JourneyEventResponse>());

        var events = await _journeyService.GetSessionEventsAsync(sessionId);
        var response = events.Select(e => new JourneyEventResponse
        {
            Id = e.Id,
            SessionId = e.SessionId,
            UserId = e.UserId,
            EventType = e.EventType,
            PagePath = e.PagePath,
            Action = e.Action,
            Metadata = e.Metadata,
            DurationMs = e.DurationMs,
            ReferrerUrl = e.ReferrerUrl,
            Timestamp = e.Timestamp
        }).ToList();

        return Ok(response);
    }

    /// <summary>
    /// Get events for current authenticated user
    /// </summary>
    [HttpGet("user")]
    [Authorize]
    [ProducesResponseType(typeof(List<JourneyEventResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetUserEvents(
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        [FromQuery] int? limit = 100)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var events = await _journeyService.GetUserEventsAsync(userId, startDate, endDate, limit);
        var response = events.Select(e => new JourneyEventResponse
        {
            Id = e.Id,
            SessionId = e.SessionId,
            UserId = e.UserId,
            EventType = e.EventType,
            PagePath = e.PagePath,
            Action = e.Action,
            Metadata = e.Metadata,
            DurationMs = e.DurationMs,
            ReferrerUrl = e.ReferrerUrl,
            Timestamp = e.Timestamp
        }).ToList();

        return Ok(response);
    }

    /// <summary>
    /// Get or create session ID from cookie
    /// </summary>
    private string GetOrCreateSessionId()
    {
        var sessionId = Request.Cookies["pv_session"];

        if (string.IsNullOrEmpty(sessionId))
        {
            // Create new session ID
            sessionId = Guid.NewGuid().ToString();

            // Set cookie for 30 minutes (sliding expiration)
            Response.Cookies.Append("pv_session", sessionId, new CookieOptions
            {
                HttpOnly = true,
                Secure = true, // Use HTTPS
                SameSite = SameSiteMode.Strict,
                MaxAge = TimeSpan.FromMinutes(30)
            });
        }
        else
        {
            // Refresh cookie expiration
            Response.Cookies.Append("pv_session", sessionId, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                MaxAge = TimeSpan.FromMinutes(30)
            });
        }

        return sessionId;
    }

    // ===========================
    // Funnel Analysis Endpoints (Phase 2)
    // ===========================

    /// <summary>
    /// Get all predefined funnels
    /// </summary>
    [HttpGet("funnels")]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType(typeof(List<FunnelDefinition>), StatusCodes.Status200OK)]
    public IActionResult GetFunnels()
    {
        var funnels = _funnelService.GetPredefinedFunnels();
        return Ok(funnels);
    }

    /// <summary>
    /// Analyze a specific funnel
    /// </summary>
    [HttpGet("funnels/{funnelId}/analyze")]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType(typeof(FunnelAnalysisResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AnalyzeFunnel(
        string funnelId,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        [FromQuery] int? days = 30)
    {
        try
        {
            // Default to last 30 days if not specified
            var end = endDate ?? DateTime.UtcNow;
            var start = startDate ?? end.AddDays(-(days ?? 30));

            var analysis = await _funnelService.AnalyzeFunnelAsync(funnelId, start, end);
            return Ok(analysis);
        }
        catch (ArgumentException ex)
        {
            return NotFound(new ProblemDetails
            {
                Type = "/errors/not-found",
                Title = "Not Found",
                Status = StatusCodes.Status404NotFound,
                Detail = ex.Message,
                Instance = HttpContext.Request.Path
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error analyzing funnel {FunnelId}", funnelId);
            return StatusCode(500, new ProblemDetails
            {
                Type = "/errors/internal-server-error",
                Title = "Internal Server Error",
                Status = StatusCodes.Status500InternalServerError,
                Detail = "Failed to analyze funnel",
                Instance = HttpContext.Request.Path
            });
        }
    }

    // ===========================
    // Path & Session Analytics Endpoints (Phase 3)
    // ===========================

    /// <summary>
    /// Get top common user paths
    /// </summary>
    [HttpGet("paths")]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType(typeof(PathAnalysisResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTopPaths(
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        [FromQuery] int? days = 30,
        [FromQuery] int? limit = 10)
    {
        try
        {
            var end = endDate ?? DateTime.UtcNow;
            var start = startDate ?? end.AddDays(-(days ?? 30));

            var analysis = await _pathService.GetTopPathsAsync(start, end, limit ?? 10);
            return Ok(analysis);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting top paths");
            return StatusCode(500, new ProblemDetails
            {
                Type = "/errors/internal-server-error",
                Title = "Internal Server Error",
                Status = StatusCodes.Status500InternalServerError,
                Detail = "Failed to get top paths",
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Get session metrics
    /// </summary>
    [HttpGet("sessions/metrics")]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType(typeof(SessionMetricsResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSessionMetrics(
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        [FromQuery] int? days = 30)
    {
        try
        {
            var end = endDate ?? DateTime.UtcNow;
            var start = startDate ?? end.AddDays(-(days ?? 30));

            var metrics = await _pathService.GetSessionMetricsAsync(start, end);
            return Ok(metrics);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting session metrics");
            return StatusCode(500, new ProblemDetails
            {
                Type = "/errors/internal-server-error",
                Title = "Internal Server Error",
                Status = StatusCodes.Status500InternalServerError,
                Detail = "Failed to get session metrics",
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Get Sankey diagram data for path flow visualization
    /// </summary>
    [HttpGet("paths/sankey")]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType(typeof(SankeyDiagramResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSankeyData(
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        [FromQuery] int? days = 30,
        [FromQuery] int? maxDepth = 5)
    {
        try
        {
            var end = endDate ?? DateTime.UtcNow;
            var start = startDate ?? end.AddDays(-(days ?? 30));

            var data = await _pathService.GetSankeyDataAsync(start, end, maxDepth ?? 5);
            return Ok(data);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting Sankey data");
            return StatusCode(500, new ProblemDetails
            {
                Type = "/errors/internal-server-error",
                Title = "Internal Server Error",
                Status = StatusCodes.Status500InternalServerError,
                Detail = "Failed to get Sankey data",
                Instance = HttpContext.Request.Path
            });
        }
    }

    // ============================================================================
    // Data Retention & Cleanup Endpoints
    // ============================================================================

    /// <summary>
    /// Get cleanup status information
    /// </summary>
    [HttpGet("cleanup/status")]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType(typeof(CleanupStatusResponse), StatusCodes.Status200OK)]
    public IActionResult GetCleanupStatus()
    {
        var lastCleanupDate = _retentionService.LastCleanupDate;

        var response = new CleanupStatusResponse
        {
            LastCleanupDate = lastCleanupDate == DateTime.MinValue ? null : lastCleanupDate,
            LastDeletedCount = _retentionService.LastDeletedCount,
            IsScheduledServiceRunning = true // Service is always running if registered
        };

        return Ok(response);
    }

    /// <summary>
    /// Manually trigger data cleanup
    /// </summary>
    /// <remarks>
    /// Deletes journey events older than the configured retention period (default 90 days)
    /// </remarks>
    [HttpPost("cleanup")]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType(typeof(CleanupResultResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> TriggerCleanup()
    {
        try
        {
            _logger.LogInformation("Manual cleanup triggered by admin");

            var deletedCount = await _retentionService.PerformCleanupAsync();

            var response = new CleanupResultResponse
            {
                DeletedCount = deletedCount,
                CleanupDate = DateTime.UtcNow,
                Success = true,
                Message = $"Successfully deleted {deletedCount} old journey events"
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during manual cleanup");

            var response = new CleanupResultResponse
            {
                DeletedCount = 0,
                CleanupDate = DateTime.UtcNow,
                Success = false,
                Message = $"Cleanup failed: {ex.Message}"
            };

            return StatusCode(500, response);
        }
    }
}
