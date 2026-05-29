using System.ComponentModel.DataAnnotations;

namespace PromptVault.Contracts.Admin.Requests;

/// <summary>
/// Request to create an IP block
/// </summary>
public class CreateIpBlockRequest
{
    /// <summary>
    /// IP address or CIDR range to block
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string IpAddress { get; set; } = string.Empty;
    
    /// <summary>
    /// Reason for blocking
    /// </summary>
    [Required]
    public string Reason { get; set; } = string.Empty;
    
    /// <summary>
    /// Optional expiration date
    /// </summary>
    public DateTime? ExpiresAt { get; set; }
}

/// <summary>
/// Request to update an IP block
/// </summary>
public class UpdateIpBlockRequest
{
    /// <summary>
    /// Whether the block is active
    /// </summary>
    public bool IsActive { get; set; }
    
    /// <summary>
    /// Updated reason
    /// </summary>
    public string? Reason { get; set; }
    
    /// <summary>
    /// Updated expiration date
    /// </summary>
    public DateTime? ExpiresAt { get; set; }
}

/// <summary>
/// Request to review a security alert
/// </summary>
public class ReviewSecurityAlertRequest
{
    /// <summary>
    /// Admin's review notes
    /// </summary>
    [Required]
    public string ReviewNotes { get; set; } = string.Empty;
}
