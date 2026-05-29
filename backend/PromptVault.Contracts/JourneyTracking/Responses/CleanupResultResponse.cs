namespace PromptVault.Contracts.JourneyTracking.Responses;

/// <summary>
/// Response for manual cleanup trigger
/// </summary>
public class CleanupResultResponse
{
    public int DeletedCount { get; set; }
    public DateTime CleanupDate { get; set; }
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
}
