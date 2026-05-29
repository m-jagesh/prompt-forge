namespace PromptVault.Contracts.Versioning.Responses;

/// <summary>
/// Response after incrementing prompt copy count
/// </summary>
public class CopyResponse
{
    /// <summary>
    /// ID of the copied prompt
    /// </summary>
    public Guid PromptId { get; set; }

    /// <summary>
    /// Updated copy count after increment
    /// </summary>
    public int CopyCount { get; set; }

    /// <summary>
    /// Whether the increment operation succeeded
    /// </summary>
    public bool Success { get; set; }
}
