namespace PromptVault.Contracts.JourneyTracking.Responses;

/// <summary>
/// Response for cleanup status query
/// </summary>
public class CleanupStatusResponse
{
    public DateTime? LastCleanupDate { get; set; }
    public int LastDeletedCount { get; set; }
    public bool IsScheduledServiceRunning { get; set; }
}
