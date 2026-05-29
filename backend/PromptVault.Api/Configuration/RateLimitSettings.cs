using System.ComponentModel.DataAnnotations;

namespace PromptVault.Api.Configuration;

/// <summary>
/// Configuration settings for rate limiting.
/// </summary>
public class RateLimitSettings
{
    /// <summary>
    /// Gets or sets the global rate limit permit limit per window.
    /// </summary>
    [Range(1, 10000, ErrorMessage = "GlobalPermitLimit must be between 1 and 10000")]
    public int GlobalPermitLimit { get; set; } = 100;

    /// <summary>
    /// Gets or sets the global rate limit window in minutes.
    /// </summary>
    [Range(1, 60, ErrorMessage = "GlobalWindowMinutes must be between 1 and 60")]
    public int GlobalWindowMinutes { get; set; } = 1;

    /// <summary>
    /// Gets or sets the comment voting permit limit per window.
    /// </summary>
    [Range(1, 100, ErrorMessage = "CommentVotingPermitLimit must be between 1 and 100")]
    public int CommentVotingPermitLimit { get; set; } = 10;

    /// <summary>
    /// Gets or sets the comment voting window in minutes.
    /// </summary>
    [Range(1, 60, ErrorMessage = "CommentVotingWindowMinutes must be between 1 and 60")]
    public int CommentVotingWindowMinutes { get; set; } = 1;

    /// <summary>
    /// Gets or sets the copy operations permit limit per window.
    /// </summary>
    [Range(1, 1000, ErrorMessage = "CopyOperationsPermitLimit must be between 1 and 1000")]
    public int CopyOperationsPermitLimit { get; set; } = 30;

    /// <summary>
    /// Gets or sets the copy operations window in minutes.
    /// </summary>
    [Range(1, 60, ErrorMessage = "CopyOperationsWindowMinutes must be between 1 and 60")]
    public int CopyOperationsWindowMinutes { get; set; } = 1;

    /// <summary>
    /// Gets or sets the flag submission permit limit per window.
    /// </summary>
    [Range(1, 100, ErrorMessage = "FlagSubmissionPermitLimit must be between 1 and 100")]
    public int FlagSubmissionPermitLimit { get; set; } = 10;

    /// <summary>
    /// Gets or sets the flag submission window in hours.
    /// </summary>
    [Range(1, 24, ErrorMessage = "FlagSubmissionWindowHours must be between 1 and 24")]
    public int FlagSubmissionWindowHours { get; set; } = 1;

    /// <summary>
    /// Gets or sets the number of segments per window for sliding window rate limiters.
    /// </summary>
    [Range(2, 10, ErrorMessage = "SegmentsPerWindow must be between 2 and 10")]
    public int SegmentsPerWindow { get; set; } = 6;

    /// <summary>
    /// Gets or sets the retry-after header value in seconds when rate limit is exceeded.
    /// </summary>
    [Range(1, 3600, ErrorMessage = "RetryAfterSeconds must be between 1 and 3600")]
    public int RetryAfterSeconds { get; set; } = 60;

    /// <summary>
    /// Gets or sets whether rate limiting is enabled.
    /// </summary>
    public bool Enabled { get; set; } = true;
}
