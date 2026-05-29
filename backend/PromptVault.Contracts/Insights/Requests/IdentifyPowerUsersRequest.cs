namespace PromptVault.Contracts.Insights.Requests;

/// <summary>
/// Request to identify power users
/// </summary>
public class IdentifyPowerUsersRequest
{
    /// <summary>
    /// Optional specific user ID to identify. If null, identifies all users.
    /// </summary>
    public string? UserId { get; set; }
}
