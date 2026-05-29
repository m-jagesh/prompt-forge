namespace PromptVault.Contracts.Versioning.Responses;

/// <summary>
/// Response DTO for restore version operation.
/// Indicates successful non-destructive restore (creates new version from old content).
/// </summary>
public class RestoreVersionResponse
{
    /// <summary>
    /// ID of the prompt that was restored
    /// </summary>
    public Guid PromptId { get; set; }

    /// <summary>
    /// Version number that was restored FROM (source version)
    /// </summary>
    public int RestoredFromVersion { get; set; }

    /// <summary>
    /// NEW version number created by the restore operation
    /// (always higher than current max version)
    /// </summary>
    public int NewVersionNumber { get; set; }

    /// <summary>
    /// Human-readable success message
    /// </summary>
    public string Message { get; set; } = string.Empty;
}
