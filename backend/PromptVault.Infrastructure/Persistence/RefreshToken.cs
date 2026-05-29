namespace PromptVault.Infrastructure.Persistence;

/// <summary>
/// Represents a persisted refresh token for JWT rotation (FR-004).
/// Migrated from Data.Entities.RefreshToken (Phase 3 cleanup).
/// </summary>
public class RefreshToken
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string TokenHash { get; set; } = string.Empty; // SHA256 hash of refresh token
    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime? RevokedAt { get; set; }
    public string? RevokedReason { get; set; } // Reason for revocation (logout, security, etc.)

    // Token rotation tracking
    public string? ReplacedByTokenHash { get; set; } // Hash of token that replaced this one
    public DateTime? ReplacedAt { get; set; } // When this token was rotated
    public string? ReplacesTokenHash { get; set; } // Hash of token this one replaced (for chain tracking)

    // IP tracking
    public string? CreatedByIp { get; set; }
    public string? RevokedByIp { get; set; }

    // Navigation
    public ApplicationUser User { get; set; } = null!;

    // Computed properties
    public bool IsActive =>
        RevokedAt == null && ReplacedByTokenHash == null && ExpiresAt > DateTime.UtcNow;
    public bool IsExpired => ExpiresAt <= DateTime.UtcNow;
    public bool IsRevoked => RevokedAt != null;
}
