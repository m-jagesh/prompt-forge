namespace PromptVault.Contracts.Notifications;

/// <summary>
/// Response DTO for email queue status information.
/// </summary>
public record EmailQueueStatusResponse
{
    /// <summary>
    /// Gets or initializes the current number of pending emails in the queue.
    /// </summary>
    public int PendingCount { get; init; }

    /// <summary>
    /// Gets or initializes the number of emails being processed.
    /// </summary>
    public int ProcessingCount { get; init; }

    /// <summary>
    /// Gets or initializes the number of emails scheduled for retry.
    /// </summary>
    public int RetryCount { get; init; }

    /// <summary>
    /// Gets or initializes the oldest pending email timestamp.
    /// </summary>
    public DateTime? OldestPendingAt { get; init; }

    /// <summary>
    /// Gets or initializes the most recent email sent timestamp.
    /// </summary>
    public DateTime? LastSentAt { get; init; }

    /// <summary>
    /// Gets or initializes whether the email processor is currently running.
    /// </summary>
    public bool ProcessorRunning { get; init; }

    /// <summary>
    /// Gets or initializes the last time the processor executed.
    /// </summary>
    public DateTime? LastProcessorRunAt { get; init; }

    /// <summary>
    /// Gets or initializes breakdown by priority.
    /// </summary>
    public required Dictionary<string, int> CountsByPriority { get; init; }

    /// <summary>
    /// Gets or initializes breakdown by email type.
    /// </summary>
    public required Dictionary<string, int> CountsByType { get; init; }
}
