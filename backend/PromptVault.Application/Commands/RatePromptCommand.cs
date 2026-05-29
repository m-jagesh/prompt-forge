namespace PromptVault.Application.Commands;

/// <summary>
/// Command for rating a prompt.
/// </summary>
public sealed class RatePromptCommand
{
    /// <summary>
    /// The ID of the prompt to rate.
    /// </summary>
    public required Guid PromptId { get; init; }

    /// <summary>
    /// Session ID of the rater.
    /// </summary>
    public required string RaterSessionId { get; init; }

    /// <summary>
    /// User ID of the rater (if authenticated).
    /// </summary>
    public string? RaterUserId { get; init; }

    /// <summary>
    /// The rating value (1-5).
    /// </summary>
    public required int RatingValue { get; init; }
}
