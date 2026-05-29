namespace PromptVault.Contracts.Insights.Responses;

/// <summary>
/// Response for power user identification operation
/// </summary>
public class PowerUserIdentifiedResponse
{
    /// <summary>
    /// Success message
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// The identified power user data
    /// </summary>
    public PowerUserResponse? PowerUser { get; set; }
}
