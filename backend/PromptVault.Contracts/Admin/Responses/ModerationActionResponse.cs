namespace PromptVault.Contracts.Admin.Responses;

/// <summary>
/// Response for moderation actions (hide/unhide)
/// </summary>
public class ModerationActionResponse
{
    /// <summary>
    /// Unique identifier for the action
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Type of moderation action performed
    /// </summary>
    public string ActionType { get; set; } = string.Empty;

    /// <summary>
    /// Type of target (prompt, comment, user, flag)
    /// </summary>
    public string TargetType { get; set; } = string.Empty;

    /// <summary>
    /// ID of the target entity
    /// </summary>
    public string TargetId { get; set; } = string.Empty;

    /// <summary>
    /// Title or name of the target entity
    /// </summary>
    public string? TargetTitle { get; set; }

    /// <summary>
    /// Email of the user who performed the action
    /// </summary>
    public string PerformedBy { get; set; } = string.Empty;

    /// <summary>
    /// Timestamp when the action was performed
    /// </summary>
    public DateTime PerformedAt { get; set; }

    /// <summary>
    /// Reason for the moderation action
    /// </summary>
    public string? Reason { get; set; }
    /// <summary>
    /// Whether the action was successful
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// ID of the prompt that was moderated
    /// </summary>
    public Guid PromptId { get; set; }

    /// <summary>
    /// Action performed (Hide or Unhide)
    /// </summary>
    public string Action { get; set; } = string.Empty;

    /// <summary>
    /// ID of the moderator who performed the action
    /// </summary>
    public string ModeratorId { get; set; } = string.Empty;

    /// <summary>
    /// Timestamp of the action (UTC)
    /// </summary>
    public DateTime Timestamp { get; set; }
}
