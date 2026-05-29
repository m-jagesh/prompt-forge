namespace PromptVault.Infrastructure.Persistence;

/// <summary>
/// Infrastructure entity for security alerts and suspicious activity detection
/// </summary>
public class SecurityAlert
{
    public int Id { get; set; }
    
    /// <summary>
    /// Type of alert: FailedLogin, SuspiciousActivity, BruteForce, RateLimitExceeded, etc.
    /// </summary>
    public string AlertType { get; set; } = string.Empty;
    
    /// <summary>
    /// Severity level: Low, Medium, High, Critical
    /// </summary>
    public string Severity { get; set; } = "Medium";
    
    /// <summary>
    /// Alert description/message
    /// </summary>
    public string Message { get; set; } = string.Empty;
    
    /// <summary>
    /// IP address associated with this alert
    /// </summary>
    public string? IpAddress { get; set; }
    
    /// <summary>
    /// User ID if authenticated, null if anonymous
    /// </summary>
    public string? UserId { get; set; }
    
    /// <summary>
    /// User agent string
    /// </summary>
    public string? UserAgent { get; set; }
    
    /// <summary>
    /// Request path that triggered the alert
    /// </summary>
    public string? RequestPath { get; set; }
    
    /// <summary>
    /// Additional metadata (JSON)
    /// </summary>
    public string? Metadata { get; set; }
    
    /// <summary>
    /// When this alert was created
    /// </summary>
    public DateTime CreatedAt { get; set; }
    
    /// <summary>
    /// Whether this alert has been reviewed by an admin
    /// </summary>
    public bool IsReviewed { get; set; } = false;
    
    /// <summary>
    /// Admin who reviewed this alert
    /// </summary>
    public string? ReviewedBy { get; set; }
    
    /// <summary>
    /// When this alert was reviewed
    /// </summary>
    public DateTime? ReviewedAt { get; set; }
    
    /// <summary>
    /// Admin's notes on the alert
    /// </summary>
    public string? ReviewNotes { get; set; }
    
    /// <summary>
    /// Navigation property to the user
    /// </summary>
    public ApplicationUser? User { get; set; }
    
    /// <summary>
    /// Navigation property to the admin who reviewed
    /// </summary>
    public ApplicationUser? ReviewedByUser { get; set; }
}
