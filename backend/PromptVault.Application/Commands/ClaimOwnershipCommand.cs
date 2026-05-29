namespace PromptVault.Application.Commands;

/// <summary>
/// Command for claiming ownership of a prompt.
/// </summary>
public sealed class ClaimOwnershipCommand
{
    /// <summary>
    /// The ID of the prompt to claim.
    /// </summary>
    public required Guid PromptId { get; init; }

    /// <summary>
    /// Session ID of the original author.
    /// </summary>
    public required string AuthorSessionId { get; init; }

    /// <summary>
    /// User ID of the authenticated user claiming ownership.
    /// </summary>
    public required string OwnerUserId { get; init; }

    /// <summary>
    /// Display name of the owner.
    /// </summary>
    public required string OwnerName { get; init; }
}
