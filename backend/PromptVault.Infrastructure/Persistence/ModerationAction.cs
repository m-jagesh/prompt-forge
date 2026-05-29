namespace PromptVault.Infrastructure.Persistence;

/// <summary>
/// Represents a moderation action performed by an admin or moderator.
/// Infrastructure entity for audit history and moderation analytics.
/// Migrated from Data.Entities.ModerationAction (Phase 3 cleanup).
/// </summary>
public class ModerationAction
{
    /// <summary>
    /// Unique identifier for the moderation action
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Type of action performed (hide_prompt, unhide_prompt, suspend_user, etc.)
    /// </summary>
    public string ActionType { get; set; } = string.Empty;

    /// <summary>
    /// Type of target entity (prompt, comment, user, flag)
    /// </summary>
    public string TargetType { get; set; } = string.Empty;

    /// <summary>
    /// ID of the target entity (stored as string for flexibility)
    /// </summary>
    public string TargetId { get; set; } = string.Empty;

    /// <summary>
    /// Title or name of the target entity (denormalized for performance)
    /// </summary>
    public string? TargetTitle { get; set; }

    /// <summary>
    /// ID of the user who performed the action
    /// </summary>
    public string PerformedByUserId { get; set; } = string.Empty;

    /// <summary>
    /// User who performed the action
    /// </summary>
    public ApplicationUser? PerformedByUser { get; set; }

    /// <summary>
    /// Timestamp when the action was performed
    /// </summary>
    public DateTime PerformedAt { get; set; }

    /// <summary>
    /// Reason for the moderation action
    /// </summary>
    public string? Reason { get; set; }
}
