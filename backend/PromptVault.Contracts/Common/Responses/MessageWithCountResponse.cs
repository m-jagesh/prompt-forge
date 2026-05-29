namespace PromptVault.Contracts.Common.Responses;

/// <summary>
/// Generic message response with a count field
/// </summary>
public class MessageWithCountResponse
{
    /// <summary>
    /// The message content
    /// </summary>
    public required string Message { get; init; }
    
    /// <summary>
    /// Count value
    /// </summary>
    public int Count { get; init; }
}
