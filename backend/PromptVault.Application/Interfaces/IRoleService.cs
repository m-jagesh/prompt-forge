using PromptVault.Contracts.Admin.Requests;
using PromptVault.Contracts.Admin.Responses;

namespace PromptVault.Application.Interfaces;

/// <summary>
/// Service for managing user roles and role assignments.
/// Phase 5: User Story 3 - Role Assignment Management (Nov 6, 2025)
/// </summary>
public interface IRoleService
{
    /// <summary>
    /// Assigns a role to a user.
    /// </summary>
    /// <param name="userId">The ID of the user to assign the role to.</param>
    /// <param name="roleName">The name of the role to assign (Admin, Moderator, or User).</param>
    /// <param name="actorId">The ID of the user performing the role assignment (for audit logging).</param>
    /// <returns>A task that represents the asynchronous operation, containing the result of the role assignment.</returns>
    Task<RoleAssignmentResponse> AssignRoleAsync(Guid userId, string roleName, Guid actorId);

    /// <summary>
    /// Removes a role from a user. Prevents removal of the last Admin role.
    /// </summary>
    /// <param name="userId">The ID of the user to remove the role from.</param>
    /// <param name="roleName">The name of the role to remove.</param>
    /// <param name="actorId">The ID of the user performing the role removal (for audit logging).</param>
    /// <returns>A task that represents the asynchronous operation, containing the result of the role removal.</returns>
    Task<RoleRemovalResponse> RemoveRoleAsync(Guid userId, string roleName, Guid actorId);

    /// <summary>
    /// Gets all roles assigned to a user.
    /// </summary>
    /// <param name="userId">The ID of the user.</param>
    /// <returns>A task that represents the asynchronous operation, containing the list of role names.</returns>
    Task<IList<string>> GetUserRolesAsync(Guid userId);

    /// <summary>
    /// Gets all users who have a specific role.
    /// </summary>
    /// <param name="roleName">The name of the role.</param>
    /// <returns>A task that represents the asynchronous operation, containing the list of users with the role.</returns>
    Task<IList<UserRoleResponse>> GetUsersInRoleAsync(string roleName);
}
