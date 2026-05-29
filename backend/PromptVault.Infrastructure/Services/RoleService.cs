using System.Text.Json;
using Microsoft.Extensions.Logging;
using PromptVault.Application.Interfaces;
using PromptVault.Contracts.Admin.Requests;
using PromptVault.Contracts.Admin.Responses;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Infrastructure.Services;

/// <summary>
/// Service for managing user roles and role assignments.
/// Implements RBAC role management with audit logging and last admin prevention.
/// AUTH_MIGRATION Phase 2: Updated to use IUserService instead of ASP.NET Identity
/// </summary>
public class RoleService : IRoleService
{
    private readonly IUserService _userService;
    private readonly PromptVaultDbContext _dbContext;
    private readonly ILogger<RoleService> _logger;

    private static readonly string[] AllowedRoles = { "Admin", "Moderator", "User" };

    public RoleService(
        IUserService userService,
        PromptVaultDbContext dbContext,
        ILogger<RoleService> logger)
    {
        _userService = userService ?? throw new ArgumentNullException(nameof(userService));
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Assigns a role to a user with audit logging.
    /// </summary>
    public async Task<RoleAssignmentResponse> AssignRoleAsync(Guid userId, string roleName, Guid actorId)
    {
        _logger.LogInformation(
            "AssignRoleAsync called: UserId={UserId}, RoleName={RoleName}, ActorId={ActorId}",
            userId, roleName, actorId);

        // Validate role name
        if (!AllowedRoles.Contains(roleName))
        {
            var errorMessage = $"Invalid role name. Allowed roles: {string.Join(", ", AllowedRoles)}";
            _logger.LogWarning(errorMessage);
            throw new ArgumentException(errorMessage, nameof(roleName));
        }

        // Find user
        var user = await _userService.GetByIdAsync(userId.ToString());
        if (user == null)
        {
            var errorMessage = $"User with ID {userId} not found";
            _logger.LogWarning(errorMessage);
            throw new InvalidOperationException(errorMessage);
        }

        // Check if user already has the role
        var roles = user.GetRoles();
        if (roles.Contains(roleName))
        {
            _logger.LogInformation("User {UserId} already has role {RoleName}", userId, roleName);

            // Return success even if already in role (idempotent)
            return new RoleAssignmentResponse
            {
                Success = true,
                UserId = userId,
                RoleName = roleName,
                AssignedBy = actorId,
                AssignedAt = DateTime.UtcNow
            };
        }

        // Add role to user
        await _userService.AddRoleAsync(userId.ToString(), roleName);

        _logger.LogInformation("Role {RoleName} assigned successfully to user {UserId}", roleName, userId);

        // Get actor for audit
        var actor = await _userService.GetByIdAsync(actorId.ToString());
        var actorEmail = actor?.Email ?? actorId.ToString();

        // Create audit event
        var auditEvent = new AuditEvent
        {
            Id = Guid.NewGuid(),
            EventType = "RoleAssigned",
            EntityType = "User",
            EntityId = userId,
            UserId = actorId.ToString(),
            Timestamp = DateTime.UtcNow,
            Metadata = JsonSerializer.Serialize(new
            {
                roleName,
                assignedBy = actorEmail,
                assignedAt = DateTime.UtcNow,
                targetUserId = userId.ToString(),
                targetUserEmail = user.Email
            })
        };

        _dbContext.AuditEvents.Add(auditEvent);
        await _dbContext.SaveChangesAsync();

        _logger.LogInformation("Audit event created for role assignment: EventId={EventId}", auditEvent.Id);

        return new RoleAssignmentResponse
        {
            Success = true,
            UserId = userId,
            RoleName = roleName,
            AssignedBy = actorId,
            AssignedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Removes a role from a user with last admin prevention and audit logging.
    /// </summary>
    public async Task<RoleRemovalResponse> RemoveRoleAsync(Guid userId, string roleName, Guid actorId)
    {
        _logger.LogInformation(
            "RemoveRoleAsync called: UserId={UserId}, RoleName={RoleName}, ActorId={ActorId}",
            userId, roleName, actorId);

        // Validate role name
        if (!AllowedRoles.Contains(roleName))
        {
            var errorMessage = $"Invalid role name. Allowed roles: {string.Join(", ", AllowedRoles)}";
            _logger.LogWarning(errorMessage);
            throw new ArgumentException(errorMessage, nameof(roleName));
        }

        // Find user
        var user = await _userService.GetByIdAsync(userId.ToString());
        if (user == null)
        {
            var errorMessage = $"User with ID {userId} not found";
            _logger.LogWarning(errorMessage);
            throw new InvalidOperationException(errorMessage);
        }

        // Check if user has the role
        var roles = user.GetRoles();
        if (!roles.Contains(roleName))
        {
            var errorMessage = $"User {userId} does not have the {roleName} role";
            _logger.LogWarning(errorMessage);
            throw new InvalidOperationException(errorMessage);
        }

        // CRITICAL: Last admin prevention
        if (roleName == "Admin")
        {
            var adminUsers = await _userService.GetUsersInRoleAsync("Admin");
            if (adminUsers.Count == 1 && adminUsers[0].Id == userId.ToString())
            {
                var errorMessage = "Cannot remove the last administrator role. The platform must have at least one admin.";
                _logger.LogWarning(errorMessage + " UserId={UserId}", userId);
                throw new InvalidOperationException(errorMessage);
            }
        }

        // Remove role from user
        await _userService.RemoveRoleAsync(userId.ToString(), roleName);

        _logger.LogInformation("Role {RoleName} removed successfully from user {UserId}", roleName, userId);

        // Get actor for audit
        var actor = await _userService.GetByIdAsync(actorId.ToString());
        var actorEmail = actor?.Email ?? actorId.ToString();

        // Create audit event
        var auditEvent = new AuditEvent
        {
            Id = Guid.NewGuid(),
            EventType = "RoleRemoved",
            EntityType = "User",
            EntityId = userId,
            UserId = actorId.ToString(),
            Timestamp = DateTime.UtcNow,
            Metadata = JsonSerializer.Serialize(new
            {
                roleName,
                removedBy = actorEmail,
                removedAt = DateTime.UtcNow,
                targetUserId = userId.ToString(),
                targetUserEmail = user.Email
            })
        };

        _dbContext.AuditEvents.Add(auditEvent);
        await _dbContext.SaveChangesAsync();

        _logger.LogInformation("Audit event created for role removal: EventId={EventId}", auditEvent.Id);

        return new RoleRemovalResponse
        {
            Success = true,
            UserId = userId,
            RoleName = roleName,
            RemovedBy = actorId,
            RemovedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Gets all roles assigned to a user.
    /// </summary>
    public async Task<IList<string>> GetUserRolesAsync(Guid userId)
    {
        _logger.LogInformation("GetUserRolesAsync called: UserId={UserId}", userId);

        var user = await _userService.GetByIdAsync(userId.ToString());
        if (user == null)
        {
            var errorMessage = $"User with ID {userId} not found";
            _logger.LogWarning(errorMessage);
            throw new InvalidOperationException(errorMessage);
        }

        var roles = user.GetRoles();

        _logger.LogInformation("User {UserId} has {RoleCount} roles: {Roles}",
            userId, roles.Count, string.Join(", ", roles));

        return roles;
    }

    /// <summary>
    /// Gets all users who have a specific role.
    /// </summary>
    public async Task<IList<UserRoleResponse>> GetUsersInRoleAsync(string roleName)
    {
        _logger.LogInformation("GetUsersInRoleAsync called: RoleName={RoleName}", roleName);

        // Validate role name
        if (!AllowedRoles.Contains(roleName))
        {
            var errorMessage = $"Invalid role name. Allowed roles: {string.Join(", ", AllowedRoles)}";
            _logger.LogWarning(errorMessage);
            throw new ArgumentException(errorMessage, nameof(roleName));
        }

        var users = await _userService.GetUsersInRoleAsync(roleName);
        var userRoleResponses = new List<UserRoleResponse>();

        foreach (var user in users)
        {
            var roles = user.GetRoles();

            userRoleResponses.Add(new UserRoleResponse
            {
                Id = Guid.Parse(user.Id),
                Email = user.Email ?? string.Empty,
                UserName = user.DisplayName ?? user.Email ?? "Unknown",
                Roles = roles.ToList(),
                EmailConfirmed = user.EmailConfirmed,
                EmailVerifiedAt = user.EmailVerifiedAt
            });
        }

        _logger.LogInformation("Found {UserCount} users with role {RoleName}", userRoleResponses.Count, roleName);

        return userRoleResponses;
    }
}
