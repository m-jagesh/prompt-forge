namespace PromptVault.Contracts.Common.Responses;

/// <summary>
/// Generic message response for simple success/info messages
/// </summary>
public class MessageResponse
{
    /// <summary>
    /// The message content
    /// </summary>
    public required string Message { get; init; }
}
