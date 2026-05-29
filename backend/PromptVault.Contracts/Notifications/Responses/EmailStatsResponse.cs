namespace PromptVault.Contracts.Notifications;

/// <summary>
/// Response DTO for email delivery statistics.
/// </summary>
public record EmailStatsResponse
{
    /// <summary>
    /// Gets or initializes the total number of emails queued.
    /// </summary>
    public int TotalQueued { get; init; }

    /// <summary>
    /// Gets or initializes the total number of emails successfully sent.
    /// </summary>
    public int TotalSent { get; init; }

    /// <summary>
    /// Gets or initializes the total number of failed emails.
    /// </summary>
    public int TotalFailed { get; init; }

    /// <summary>
    /// Gets or initializes the total number of emails pending.
    /// </summary>
    public int TotalPending { get; init; }

    /// <summary>
    /// Gets or initializes the success rate as a percentage (0-100).
    /// </summary>
    public decimal SuccessRate { get; init; }

    /// <summary>
    /// Gets or initializes the failure rate as a percentage (0-100).
    /// </summary>
    public decimal FailureRate { get; init; }

    /// <summary>
    /// Gets or initializes email counts by type.
    /// </summary>
    public required Dictionary<string, int> CountsByType { get; init; }

    /// <summary>
    /// Gets or initializes email counts by status.
    /// </summary>
    public required Dictionary<string, int> CountsByStatus { get; init; }

    /// <summary>
    /// Gets or initializes the average number of send attempts.
    /// </summary>
    public decimal AverageAttempts { get; init; }

    /// <summary>
    /// Gets or initializes the time range start for these statistics.
    /// </summary>
    public DateTime? FromDate { get; init; }

    /// <summary>
    /// Gets or initializes the time range end for these statistics.
    /// </summary>
    public DateTime? ToDate { get; init; }
}
