namespace PromptVault.Contracts.Admin.Responses;

/// <summary>
/// Response DTO for role removal operations.
/// </summary>
public class RoleRemovalResponse
{
    /// <summary>
    /// Indicates whether the role removal was successful.
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// The ID of the user who lost the role.
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// The name of the role that was removed.
    /// </summary>
    public string RoleName { get; set; } = string.Empty;

    /// <summary>
    /// The ID of the user who performed the role removal.
    /// </summary>
    public Guid RemovedBy { get; set; }

    /// <summary>
    /// The timestamp when the role was removed (UTC).
    /// </summary>
    public DateTime RemovedAt { get; set; }

    /// <summary>
    /// Error message if the operation failed.
    /// </summary>
    public string? ErrorMessage { get; set; }
}
