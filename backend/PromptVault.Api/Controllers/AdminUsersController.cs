using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PromptVault.Application.DTOs;
using PromptVault.Application.Interfaces;
using PromptVault.Contracts.Admin.Requests;
using PromptVault.Contracts.Admin.Responses;

namespace PromptVault.Api.Controllers;

/// <summary>
/// Controller for admin user management operations.
/// Provides endpoints for searching, viewing, suspending, and managing users.
/// Phase 5: Added role management endpoints (Nov 6, 2025)
/// AUTH_MIGRATION Phase 3: Updated to use IUserService instead of UserManager
/// </summary>
[ApiController]
[Route("api/v2/admin/users")]
[Authorize(Roles = "Admin")]
[Produces("application/json")]
public class AdminUsersController : ControllerBase
{
    private readonly IUserManagementService _userManagementService;
    private readonly IRoleService _roleService;
    private readonly IUserService _userService;
    private readonly ILogger<AdminUsersController> _logger;

    public AdminUsersController(
        IUserManagementService userManagementService,
        IRoleService roleService,
        IUserService userService,
        ILogger<AdminUsersController> logger)
    {
        _userManagementService = userManagementService ?? throw new ArgumentNullException(nameof(userManagementService));
        _roleService = roleService ?? throw new ArgumentNullException(nameof(roleService));
        _userService = userService ?? throw new ArgumentNullException(nameof(userService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Search and filter users with pagination.
    /// </summary>
    /// <param name="query">Search and filter parameters</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Paginated list of users</returns>
    /// <response code="200">Returns paginated user list</response>
    /// <response code="400">Invalid query parameters</response>
    /// <response code="401">User is not authenticated</response>
    /// <response code="403">User does not have admin role</response>
    /// <response code="500">Internal server error occurred</response>
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedUsersDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<PaginatedUsersDto>> SearchUsers(
        [FromQuery] UserSearchQuery query,
        CancellationToken ct = default)
    {
        try
        {
            // Validate query
            if (query.Page < 1)
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid page number",
                    Detail = "Page must be greater than 0",
                    Status = StatusCodes.Status400BadRequest
                });
            }

            if (query.PageSize < 1 || query.PageSize > 200)
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid page size",
                    Detail = "Page size must be between 1 and 200",
                    Status = StatusCodes.Status400BadRequest
                });
            }

            _logger.LogInformation(
                "Searching users with search={Search}, role={Role}, status={Status}, page={Page}, pageSize={PageSize}",
                query.Search, query.Role, query.Status, query.Page, query.PageSize);

            var result = await _userManagementService.SearchUsersAsync(query, ct);

            _logger.LogInformation(
                "Found {TotalCount} users, returned page {Page} of {TotalPages}",
                result.Pagination.TotalCount, result.Pagination.Page, result.Pagination.TotalPages);

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching users");
            return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
            {
                Title = "Error searching users",
                Detail = ex.Message,
                Status = StatusCodes.Status500InternalServerError
            });
        }
    }

    /// <summary>
    /// Get detailed information about a specific user.
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Complete user details including stats, activity, and moderation history</returns>
    /// <response code="200">Returns user details</response>
    /// <response code="401">User is not authenticated</response>
    /// <response code="403">User does not have admin role</response>
    /// <response code="404">User not found</response>
    /// <response code="500">Internal server error occurred</response>
    [HttpGet("{userId}")]
    [ProducesResponseType(typeof(UserDetailsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<UserDetailsDto>> GetUserDetails(
        string userId,
        CancellationToken ct = default)
    {
        try
        {
            _logger.LogInformation("Getting details for user {UserId}", userId);

            var result = await _userManagementService.GetUserDetailsAsync(userId, ct);

            return Ok(result);
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("not found"))
        {
            _logger.LogWarning("User {UserId} not found", userId);
            return NotFound(new ProblemDetails
            {
                Title = "User not found",
                Detail = ex.Message,
                Status = StatusCodes.Status404NotFound
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user details for {UserId}", userId);
            return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
            {
                Title = "Error getting user details",
                Detail = ex.Message,
                Status = StatusCodes.Status500InternalServerError
            });
        }
    }

    /// <summary>
    /// Suspend a user for a specified duration.
    /// </summary>
    /// <param name="userId">User ID to suspend</param>
    /// <param name="command">Suspension details</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Suspension result with timestamps and details</returns>
    /// <response code="200">User suspended successfully</response>
    /// <response code="400">Invalid suspension parameters or user already suspended</response>
    /// <response code="401">User is not authenticated</response>
    /// <response code="403">User does not have admin role</response>
    /// <response code="404">User not found</response>
    /// <response code="500">Internal server error occurred</response>
    [HttpPost("{userId}/suspend")]
    [ProducesResponseType(typeof(SuspensionResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<SuspensionResultDto>> SuspendUser(
        string userId,
        [FromBody] SuspendUserCommand command,
        CancellationToken ct = default)
    {
        try
        {
            // Validate command
            if (string.IsNullOrWhiteSpace(command.Reason))
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid suspension reason",
                    Detail = "Reason is required for user suspension",
                    Status = StatusCodes.Status400BadRequest
                });
            }

            if (command.DurationDays < 0)
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid duration",
                    Detail = "Duration must be 0 (permanent) or greater",
                    Status = StatusCodes.Status400BadRequest
                });
            }

            var moderatorId = User.FindFirst("sub")?.Value ?? User.Identity?.Name ?? "Unknown";

            _logger.LogInformation(
                "Suspending user {UserId} for {DurationDays} days by moderator {ModeratorId}. Reason: {Reason}",
                userId, command.DurationDays, moderatorId, command.Reason);

            var result = await _userManagementService.SuspendUserAsync(userId, command, moderatorId, ct);

            _logger.LogInformation("User {UserId} suspended successfully", userId);

            return Ok(result);
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("not found"))
        {
            _logger.LogWarning("User {UserId} not found", userId);
            return NotFound(new ProblemDetails
            {
                Title = "User not found",
                Detail = ex.Message,
                Status = StatusCodes.Status404NotFound
            });
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("already suspended"))
        {
            _logger.LogWarning("User {UserId} is already suspended", userId);
            return BadRequest(new ProblemDetails
            {
                Title = "User already suspended",
                Detail = ex.Message,
                Status = StatusCodes.Status400BadRequest
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error suspending user {UserId}", userId);
            return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
            {
                Title = "Error suspending user",
                Detail = ex.Message,
                Status = StatusCodes.Status500InternalServerError
            });
        }
    }

    /// <summary>
    /// Remove suspension from a user.
    /// </summary>
    /// <param name="userId">User ID to unsuspend</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Unsuspension result with timestamp</returns>
    /// <response code="200">User unsuspended successfully</response>
    /// <response code="400">User is not suspended</response>
    /// <response code="401">User is not authenticated</response>
    /// <response code="403">User does not have admin role</response>
    /// <response code="404">User not found</response>
    /// <response code="500">Internal server error occurred</response>
    [HttpPost("{userId}/unsuspend")]
    [ProducesResponseType(typeof(UnsuspensionResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<UnsuspensionResultDto>> UnsuspendUser(
        string userId,
        CancellationToken ct = default)
    {
        try
        {
            var moderatorId = User.FindFirst("sub")?.Value ?? User.Identity?.Name ?? "Unknown";

            _logger.LogInformation("Unsuspending user {UserId} by moderator {ModeratorId}", userId, moderatorId);

            var result = await _userManagementService.UnsuspendUserAsync(userId, moderatorId, ct);

            _logger.LogInformation("User {UserId} unsuspended successfully", userId);

            return Ok(result);
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("not found"))
        {
            _logger.LogWarning("User {UserId} not found", userId);
            return NotFound(new ProblemDetails
            {
                Title = "User not found",
                Detail = ex.Message,
                Status = StatusCodes.Status404NotFound
            });
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("not suspended"))
        {
            _logger.LogWarning("User {UserId} is not suspended", userId);
            return BadRequest(new ProblemDetails
            {
                Title = "User not suspended",
                Detail = ex.Message,
                Status = StatusCodes.Status400BadRequest
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error unsuspending user {UserId}", userId);
            return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
            {
                Title = "Error unsuspending user",
                Detail = ex.Message,
                Status = StatusCodes.Status500InternalServerError
            });
        }
    }

    /// <summary>
    /// Get paginated activity history for a user.
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <param name="page">Page number (default: 1)</param>
    /// <param name="pageSize">Page size (default: 50, max: 200)</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Paginated activity history</returns>
    /// <response code="200">Returns paginated activity history</response>
    /// <response code="400">Invalid pagination parameters</response>
    /// <response code="401">User is not authenticated</response>
    /// <response code="403">User does not have admin role</response>
    /// <response code="404">User not found</response>
    /// <response code="500">Internal server error occurred</response>
    [HttpGet("{userId}/activity")]
    [ProducesResponseType(typeof(PaginatedUserActivityDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<PaginatedUserActivityDto>> GetUserActivity(
        string userId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken ct = default)
    {
        try
        {
            // Validate pagination
            if (page < 1)
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid page number",
                    Detail = "Page must be greater than 0",
                    Status = StatusCodes.Status400BadRequest
                });
            }

            if (pageSize < 1 || pageSize > 200)
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid page size",
                    Detail = "Page size must be between 1 and 200",
                    Status = StatusCodes.Status400BadRequest
                });
            }

            _logger.LogInformation(
                "Getting activity history for user {UserId}, page {Page}, pageSize {PageSize}",
                userId, page, pageSize);

            var result = await _userManagementService.GetUserActivityHistoryAsync(userId, page, pageSize, ct);

            _logger.LogInformation(
                "Retrieved {Count} activity items for user {UserId}",
                result.Activities.Count, userId);

            return Ok(result);
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("not found"))
        {
            _logger.LogWarning("User {UserId} not found", userId);
            return NotFound(new ProblemDetails
            {
                Title = "User not found",
                Detail = ex.Message,
                Status = StatusCodes.Status404NotFound
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting activity history for user {UserId}", userId);
            return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
            {
                Title = "Error getting user activity",
                Detail = ex.Message,
                Status = StatusCodes.Status500InternalServerError
            });
        }
    }

    // ========================================================================
    // ROLE MANAGEMENT ENDPOINTS (Phase 5: US3 - Nov 6, 2025)
    // ========================================================================

    /// <summary>
    /// Assign a role to a user.
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <param name="request">Role assignment request</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Role assignment result</returns>
    /// <response code="200">Role assigned successfully</response>
    /// <response code="400">Invalid role name or user already has role</response>
    /// <response code="401">User is not authenticated</response>
    /// <response code="403">User does not have admin role</response>
    /// <response code="404">User not found</response>
    /// <response code="500">Internal server error occurred</response>
    [HttpPost("{userId}/roles")]
    [ProducesResponseType(typeof(RoleAssignmentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<RoleAssignmentResponse>> AssignRole(
        string userId,
        [FromBody] RoleAssignmentRequest request,
        CancellationToken ct = default)
    {
        try
        {
            // Validate role name
            var allowedRoles = new[] { "Admin", "Moderator", "User" };
            if (!allowedRoles.Contains(request.RoleName))
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid role name",
                    Detail = $"Role name must be one of: {string.Join(", ", allowedRoles)}",
                    Status = StatusCodes.Status400BadRequest
                });
            }

            // Get actor ID from claims
            var actorIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(actorIdStr) || !Guid.TryParse(actorIdStr, out var actorId))
            {
                _logger.LogError("Failed to extract actor ID from claims. User identity: {UserIdentity}", User.Identity?.Name);
                return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
                {
                    Title = "Invalid actor ID",
                    Detail = "Could not determine user ID from authentication claims",
                    Status = StatusCodes.Status500InternalServerError
                });
            }

            _logger.LogInformation(
                "Assigning {RoleName} role to user {UserId} by actor {ActorId}",
                request.RoleName, userId, actorId);

            var result = await _roleService.AssignRoleAsync(Guid.Parse(userId), request.RoleName, actorId);

            _logger.LogInformation("Role {RoleName} assigned successfully to user {UserId}", request.RoleName, userId);

            return Ok(result);
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("not found"))
        {
            _logger.LogWarning("User {UserId} not found", userId);
            return NotFound(new ProblemDetails
            {
                Title = "User not found",
                Detail = ex.Message,
                Status = StatusCodes.Status404NotFound
            });
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning("Invalid role assignment request: {Message}", ex.Message);
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid request",
                Detail = ex.Message,
                Status = StatusCodes.Status400BadRequest
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error assigning role to user {UserId}", userId);
            return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
            {
                Title = "Error assigning role",
                Detail = ex.Message,
                Status = StatusCodes.Status500InternalServerError
            });
        }
    }

    /// <summary>
    /// Remove a role from a user.
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <param name="roleName">Role name to remove</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Role removal result</returns>
    /// <response code="200">Role removed successfully</response>
    /// <response code="400">User doesn't have role or last admin prevention</response>
    /// <response code="401">User is not authenticated</response>
    /// <response code="403">User does not have admin role</response>
    /// <response code="404">User not found</response>
    /// <response code="500">Internal server error occurred</response>
    [HttpDelete("{userId}/roles/{roleName}")]
    [ProducesResponseType(typeof(RoleRemovalResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<RoleRemovalResponse>> RemoveRole(
        string userId,
        string roleName,
        CancellationToken ct = default)
    {
        try
        {
            // Validate role name
            var allowedRoles = new[] { "Admin", "Moderator", "User" };
            if (!allowedRoles.Contains(roleName))
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid role name",
                    Detail = $"Role name must be one of: {string.Join(", ", allowedRoles)}",
                    Status = StatusCodes.Status400BadRequest
                });
            }

            // Get actor ID from claims
            var actorIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(actorIdStr) || !Guid.TryParse(actorIdStr, out var actorId))
            {
                _logger.LogError("Failed to extract actor ID from claims. User identity: {UserIdentity}", User.Identity?.Name);
                return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
                {
                    Title = "Invalid actor ID",
                    Detail = "Could not determine user ID from authentication claims",
                    Status = StatusCodes.Status500InternalServerError
                });
            }

            _logger.LogInformation(
                "Removing {RoleName} role from user {UserId} by actor {ActorId}",
                roleName, userId, actorId);

            var result = await _roleService.RemoveRoleAsync(Guid.Parse(userId), roleName, actorId);

            _logger.LogInformation("Role {RoleName} removed successfully from user {UserId}", roleName, userId);

            return Ok(result);
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("not found"))
        {
            _logger.LogWarning("User {UserId} not found", userId);
            return NotFound(new ProblemDetails
            {
                Title = "User not found",
                Detail = ex.Message,
                Status = StatusCodes.Status404NotFound
            });
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("last administrator"))
        {
            _logger.LogWarning("Cannot remove last admin role: {Message}", ex.Message);
            return BadRequest(new ProblemDetails
            {
                Title = "Cannot remove last administrator",
                Detail = ex.Message,
                Status = StatusCodes.Status400BadRequest
            });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Invalid role removal request: {Message}", ex.Message);
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid request",
                Detail = ex.Message,
                Status = StatusCodes.Status400BadRequest
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing role from user {UserId}", userId);
            return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
            {
                Title = "Error removing role",
                Detail = ex.Message,
                Status = StatusCodes.Status500InternalServerError
            });
        }
    }

    /// <summary>
    /// Get all roles with user counts.
    /// </summary>
    /// <param name="ct">Cancellation token</param>
    /// <returns>List of roles with user counts</returns>
    /// <response code="200">Returns role statistics</response>
    /// <response code="401">User is not authenticated</response>
    /// <response code="403">User does not have admin role</response>
    /// <response code="500">Internal server error occurred</response>
    [HttpGet("~/api/v2/admin/roles")]
    [ProducesResponseType(typeof(IEnumerable<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> GetRoles(CancellationToken ct = default)
    {
        try
        {
            var roles = new[] { "Admin", "Moderator", "User" };
            var roleCounts = new List<object>();

            foreach (var roleName in roles)
            {
                // AUTH_MIGRATION: Using IUserService instead of UserManager
                var userCount = await _userService.GetUsersCountByRoleAsync(roleName);
                roleCounts.Add(new { roleName, userCount });
            }

            _logger.LogInformation("Retrieved role statistics: {RoleCount} roles", roleCounts.Count);

            return Ok(roleCounts);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting role counts");
            return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
            {
                Title = "Error getting roles",
                Detail = ex.Message,
                Status = StatusCodes.Status500InternalServerError
            });
        }
    }
}
