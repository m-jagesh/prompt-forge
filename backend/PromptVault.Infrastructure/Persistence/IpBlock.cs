namespace PromptVault.Infrastructure.Persistence;

/// <summary>
/// Infrastructure entity for IP address blocking
/// Prevents access from specific IP addresses or ranges
/// </summary>
public class IpBlock
{
    public int Id { get; set; }
    
    /// <summary>
    /// IP address or CIDR range (e.g., "192.168.1.1" or "192.168.0.0/24")
    /// </summary>
    public string IpAddress { get; set; } = string.Empty;
    
    /// <summary>
    /// Reason for blocking this IP
    /// </summary>
    public string Reason { get; set; } = string.Empty;
    
    /// <summary>
    /// Whether this block is currently active
    /// </summary>
    public bool IsActive { get; set; } = true;
    
    /// <summary>
    /// Type of block: Manual, Automatic
    /// </summary>
    public string BlockType { get; set; } = "Manual";
    
    /// <summary>
    /// When this IP was blocked
    /// </summary>
    public DateTime CreatedAt { get; set; }
    
    /// <summary>
    /// Optional expiration date (null for permanent)
    /// </summary>
    public DateTime? ExpiresAt { get; set; }
    
    /// <summary>
    /// Admin who created this block
    /// </summary>
    public string? CreatedBy { get; set; }
    
    /// <summary>
    /// Navigation property to the admin who created the block
    /// </summary>
    public ApplicationUser? CreatedByUser { get; set; }
    
    /// <summary>
    /// Last time this block was matched/triggered
    /// </summary>
    public DateTime? LastTriggeredAt { get; set; }
    
    /// <summary>
    /// Number of times this block has been triggered
    /// </summary>
    public int TriggerCount { get; set; } = 0;
}
