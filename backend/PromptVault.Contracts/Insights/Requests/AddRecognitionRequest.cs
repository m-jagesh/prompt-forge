namespace PromptVault.Contracts.Insights.Requests;

/// <summary>
/// Request to add recognition badge
/// </summary>
public class AddRecognitionRequest
{
    /// <summary>
    /// Badge name to add
    /// </summary>
    public required string BadgeName { get; set; }
}
