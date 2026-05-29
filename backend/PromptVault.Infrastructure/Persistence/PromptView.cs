namespace PromptVault.Infrastructure.Persistence;

/// <summary>
/// Represents a view/visit to a prompt (for analytics/statistics).
/// Infrastructure concern for tracking user engagement.
/// Migrated from Data.Entities.PromptView (Phase 3 cleanup).
/// </summary>
public class PromptView
{
    /// <summary>
    /// Primary key
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Foreign key to Prompt
    /// </summary>
    public Guid PromptId { get; set; }

    /// <summary>
    /// Session ID of the viewer
    /// </summary>
    public Guid SessionId { get; set; }

    /// <summary>
    /// User ID of the viewer (if authenticated)
    /// </summary>
    public string? UserId { get; set; }

    /// <summary>
    /// When the prompt was viewed
    /// </summary>
    public DateTime ViewedAt { get; set; }

    /// <summary>
    /// IP address of the viewer (for analytics/fraud detection)
    /// </summary>
    public string? IpAddress { get; set; }

    /// <summary>
    /// User agent string (for analytics)
    /// </summary>
    public string? UserAgent { get; set; }
}
