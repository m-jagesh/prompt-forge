namespace PromptVault.Contracts.Admin;

/// <summary>
/// Represents a moderator in the analytics dashboard list
/// </summary>
public class ModeratorListItemResponse
{
    /// <summary>
    /// Unique identifier of the moderator user
    /// </summary>
    public required string UserId { get; set; }

    /// <summary>
    /// Display name of the moderator
    /// </summary>
    public required string UserName { get; set; }

    /// <summary>
    /// Email address of the moderator
    /// </summary>
    public required string Email { get; set; }

    /// <summary>
    /// Date when moderator role was assigned
    /// </summary>
    public required DateTime AssignedDate { get; set; }

    /// <summary>
    /// Number of flags reviewed in the last 30 days
    /// </summary>
    public int FlagsReviewed { get; set; }

    /// <summary>
    /// Number of hide actions (prompts/comments) in the last 30 days
    /// </summary>
    public int ActionsHide { get; set; }

    /// <summary>
    /// Number of unhide actions in the last 30 days
    /// </summary>
    public int ActionsUnhide { get; set; }

    /// <summary>
    /// Number of dismiss flag actions in the last 30 days
    /// </summary>
    public int ActionsDismiss { get; set; }

    /// <summary>
    /// Date of last moderation activity, null if never active
    /// </summary>
    public DateTime? LastActiveDate { get; set; }
}
