namespace PromptVault.Contracts.Ownership.Events;

/// <summary>
/// Progress event model for long-running claim operations (>100 prompts)
/// Used for Server-Sent Events (SSE) or polling endpoints
/// </summary>
public class ClaimProgressEvent
{
    /// <summary>
    /// Unique identifier for this claim operation
    /// </summary>
    public string OperationId { get; set; } = string.Empty;

    /// <summary>
    /// Total number of prompts to be claimed
    /// </summary>
    public int TotalPrompts { get; set; }

    /// <summary>
    /// Number of prompts processed so far
    /// </summary>
    public int ProcessedPrompts { get; set; }

    /// <summary>
    /// Percentage complete (0-100)
    /// </summary>
    public int PercentageComplete { get; set; }

    /// <summary>
    /// Current batch being processed (1-indexed)
    /// </summary>
    public int CurrentBatch { get; set; }

    /// <summary>
    /// Total number of batches to process
    /// </summary>
    public int TotalBatches { get; set; }

    /// <summary>
    /// Current status of the operation
    /// </summary>
    public ClaimProgressStatus Status { get; set; }

    /// <summary>
    /// Optional message about current progress
    /// </summary>
    public string? Message { get; set; }

    /// <summary>
    /// Timestamp of this progress update
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// Status values for claim progress events
/// </summary>
public enum ClaimProgressStatus
{
    /// <summary>
    /// Operation has started
    /// </summary>
    Started,

    /// <summary>
    /// Currently processing batches
    /// </summary>
    InProgress,

    /// <summary>
    /// Operation completed successfully
    /// </summary>
    Completed,

    /// <summary>
    /// Operation failed with errors
    /// </summary>
    Failed,

    /// <summary>
    /// Operation completed with partial success
    /// </summary>
    PartialSuccess,
}
