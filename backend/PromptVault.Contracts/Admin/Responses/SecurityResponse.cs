namespace PromptVault.Contracts.Admin.Responses;

/// <summary>
/// Response containing IP block details
/// </summary>
public class IpBlockResponse
{
    public int Id { get; set; }
    public string IpAddress { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public string BlockType { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public string? CreatedBy { get; set; }
    public string? CreatedByName { get; set; }
    public DateTime? LastTriggeredAt { get; set; }
    public int TriggerCount { get; set; }
}

/// <summary>
/// Response containing all IP blocks
/// </summary>
public class IpBlocksResponse
{
    public List<IpBlockResponse> Blocks { get; set; } = new();
    public int TotalCount { get; set; }
    public int ActiveCount { get; set; }
}

/// <summary>
/// Response containing security alert details
/// </summary>
public class SecurityAlertResponse
{
    public int Id { get; set; }
    public string AlertType { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? IpAddress { get; set; }
    public string? UserId { get; set; }
    public string? UserEmail { get; set; }
    public string? UserAgent { get; set; }
    public string? RequestPath { get; set; }
    public string? Metadata { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsReviewed { get; set; }
    public string? ReviewedBy { get; set; }
    public string? ReviewedByName { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public string? ReviewNotes { get; set; }
}

/// <summary>
/// Response containing all security alerts
/// </summary>
public class SecurityAlertsResponse
{
    public List<SecurityAlertResponse> Alerts { get; set; } = new();
    public int TotalCount { get; set; }
    public int UnreviewedCount { get; set; }
    public int CriticalCount { get; set; }
}

/// <summary>
/// Response containing failed login statistics
/// </summary>
public class FailedLoginStatsResponse
{
    public int TotalFailedLogins { get; set; }
    public int UniqueIpAddresses { get; set; }
    public int UniqueUsers { get; set; }
    public List<FailedLoginByIpResponse> TopFailedIps { get; set; } = new();
    public List<FailedLoginByUserResponse> TopFailedUsers { get; set; } = new();
}

public class FailedLoginByIpResponse
{
    public string IpAddress { get; set; } = string.Empty;
    public int FailedAttempts { get; set; }
    public DateTime LastAttempt { get; set; }
}

public class FailedLoginByUserResponse
{
    public string UserId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int FailedAttempts { get; set; }
    public DateTime LastAttempt { get; set; }
}
