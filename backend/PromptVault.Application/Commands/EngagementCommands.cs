namespace PromptVault.Application.Commands;

/// <summary>
/// Command for recording a prompt view.
/// </summary>
public sealed class RecordPromptViewCommand
{
    /// <summary>
    /// The ID of the prompt being viewed.
    /// </summary>
    public required Guid PromptId { get; init; }

    /// <summary>
    /// Session ID of the viewer.
    /// </summary>
    public required string ViewerSessionId { get; init; }
}

/// <summary>
/// Command for recording a prompt copy.
/// </summary>
public sealed class RecordPromptCopyCommand
{
    /// <summary>
    /// The ID of the prompt being copied.
    /// </summary>
    public required Guid PromptId { get; init; }

    /// <summary>
    /// Session ID of the copier.
    /// </summary>
    public required string CopierSessionId { get; init; }
}
