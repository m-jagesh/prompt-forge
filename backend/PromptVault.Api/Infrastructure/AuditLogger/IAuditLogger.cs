namespace PromptVault.Api.Infrastructure.AuditLogger;

public interface IAuditLogger
{
    Task LogAsync(
        string eventType,
        string? userId = null,
        Guid? sessionId = null,
        Guid? promptId = null,
        object? metadata = null,
        string? ipAddress = null,
        CancellationToken ct = default
    );

    /// <summary>
    /// Logs an attempt by an Admin or Moderator to create content (blocked by authorization policy).
    /// </summary>
    /// <param name="userId">The ID of the user who attempted content creation</param>
    /// <param name="role">The role that caused the block (Admin or Moderator)</param>
    /// <param name="action">The action that was attempted (e.g., CreatePrompt, CreateComment)</param>
    /// <param name="ipAddress">The IP address of the requester (optional)</param>
    /// <param name="ct">Cancellation token</param>
    Task LogContentCreationBlockedAsync(
        string userId,
        string role,
        string action,
        string? ipAddress = null,
        CancellationToken ct = default
    );
}
