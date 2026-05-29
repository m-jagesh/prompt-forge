namespace PromptVault.Contracts.Admin.Responses;

/// <summary>
/// Response for bulk operation on prompts
/// </summary>
public class BulkPromptOperationResponse
{
    /// <summary>
    /// Number of successfully processed items
    /// </summary>
    public int SuccessCount { get; set; }

    /// <summary>
    /// Number of failed items
    /// </summary>
    public int FailedCount { get; set; }

    /// <summary>
    /// Total number of items requested
    /// </summary>
    public int TotalRequested { get; set; }

    /// <summary>
    /// List of successful prompt IDs
    /// </summary>
    public List<Guid> SuccessfulIds { get; set; } = new();

    /// <summary>
    /// List of failed operations with reasons
    /// </summary>
    public List<BulkOperationError> Errors { get; set; } = new();

    /// <summary>
    /// Total time taken in milliseconds
    /// </summary>
    public long ProcessingTimeMs { get; set; }

    /// <summary>
    /// Moderator who performed the action
    /// </summary>
    public string ModeratorId { get; set; } = string.Empty;

    /// <summary>
    /// Action performed (Hide or Unhide)
    /// </summary>
    public string Action { get; set; } = string.Empty;

    /// <summary>
    /// Timestamp when operation completed
    /// </summary>
    public DateTime CompletedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// Error details for failed bulk operation item
/// </summary>
public class BulkOperationError
{
    /// <summary>
    /// Prompt ID that failed
    /// </summary>
    public Guid PromptId { get; set; }

    /// <summary>
    /// Error message
    /// </summary>
    public string Error { get; set; } = string.Empty;
}
