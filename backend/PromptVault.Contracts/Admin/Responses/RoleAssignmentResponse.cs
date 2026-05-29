namespace PromptVault.Contracts.Admin.Responses;

/// <summary>
/// Response DTO for role assignment operations.
/// </summary>
public class RoleAssignmentResponse
{
    /// <summary>
    /// Indicates whether the role assignment was successful.
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// The ID of the user who received the role.
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// The name of the role that was assigned.
    /// </summary>
    public string RoleName { get; set; } = string.Empty;

    /// <summary>
    /// The ID of the user who performed the role assignment.
    /// </summary>
    public Guid AssignedBy { get; set; }

    /// <summary>
    /// The timestamp when the role was assigned (UTC).
    /// </summary>
    public DateTime AssignedAt { get; set; }

    /// <summary>
    /// Error message if the operation failed.
    /// </summary>
    public string? ErrorMessage { get; set; }
}
