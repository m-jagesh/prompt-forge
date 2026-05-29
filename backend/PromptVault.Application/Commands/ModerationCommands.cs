namespace PromptVault.Application.Commands;

/// <summary>
/// Command for hiding a prompt (moderation).
/// </summary>
public sealed class HidePromptCommand
{
    /// <summary>
    /// The ID of the prompt to hide.
    /// </summary>
    public required Guid PromptId { get; init; }

    /// <summary>
    /// The reason for hiding the prompt.
    /// </summary>
    public required string Reason { get; init; }

    /// <summary>
    /// User ID of the moderator.
    /// </summary>
    public required string ModeratedByUserId { get; init; }
}

/// <summary>
/// Command for unhiding a prompt (restoring visibility).
/// </summary>
public sealed class UnhidePromptCommand
{
    /// <summary>
    /// The ID of the prompt to unhide.
    /// </summary>
    public required Guid PromptId { get; init; }

    /// <summary>
    /// User ID of the moderator.
    /// </summary>
    public required string ModeratedByUserId { get; init; }
}
