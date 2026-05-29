namespace PromptVault.Infrastructure.Persistence;

/// <summary>
/// Security event for audit logging of authentication and authorization events
/// FEATURE_027: Security Enhancements - Authentication Improvements
/// </summary>
public class SecurityEvent
{
    public Guid Id { get; set; }
    
    /// <summary>
    /// Type of security event
    /// </summary>
    public SecurityEventType EventType { get; set; }
    
    /// <summary>
    /// User ID involved in the event (if applicable)
    /// </summary>
    public string? UserId { get; set; }
    
    /// <summary>
    /// IP address from which the event originated
    /// </summary>
    public string? IpAddress { get; set; }
    
    /// <summary>
    /// User agent string
    /// </summary>
    public string? UserAgent { get; set; }
    
    /// <summary>
    /// Additional event details (JSON)
    /// </summary>
    public string? Details { get; set; }
    
    /// <summary>
    /// Whether this event represents suspicious activity
    /// </summary>
    public bool IsSuspicious { get; set; }
    
    /// <summary>
    /// Severity level
    /// </summary>
    public SecurityEventSeverity Severity { get; set; }
    
    /// <summary>
    /// When the event occurred
    /// </summary>
    public DateTime CreatedAt { get; set; }
    
    // Navigation
    public ApplicationUser? User { get; set; }
}

/// <summary>
/// Types of security events
/// </summary>
public enum SecurityEventType
{
    // Authentication
    LoginSuccess = 1,
    LoginFailure = 2,
    LoginLocked = 3,
    
    // Token management
    TokenRefreshSuccess = 10,
    TokenRefreshFailure = 11,
    TokenReuseDetected = 12,
    TokenRevoked = 13,
    TokenExpired = 14,
    
    // Session management
    LogoutSuccess = 20,
    LogoutAllDevices = 21,
    SessionTimeout = 22,
    
    // Account actions
    PasswordChanged = 30,
    PasswordResetRequested = 31,
    PasswordResetCompleted = 32,
    EmailChanged = 33,
    EmailVerified = 34,
    
    // Security violations
    RateLimitExceeded = 40,
    XssAttemptBlocked = 41,
    SqlInjectionAttemptBlocked = 42,
    CsrfValidationFailed = 43,
    UnauthorizedAccessAttempt = 44,
    
    // Admin actions
    AccountLocked = 50,
    AccountUnlocked = 51,
    AccountDeleted = 52,
    RoleAssigned = 53,
    RoleRemoved = 54,
    IpBlocked = 55,
    IpUnblocked = 56,
}

/// <summary>
/// Severity levels for security events
/// </summary>
public enum SecurityEventSeverity
{
    Info = 0,
    Warning = 1,
    Error = 2,
    Critical = 3,
}
