namespace PromptVault.Infrastructure.Persistence;

/// <summary>
/// Entity representing a password reset token.
/// Single-use tokens with 1-hour expiry for secure password reset flow.
/// Migrated from Data.Entities.PasswordResetToken (Phase 3 cleanup).
/// </summary>
public class PasswordResetToken
{
    public Guid Id { get; set; }

    /// <summary>
    /// Reference to the user who requested the password reset.
    /// </summary>
    public string UserId { get; set; } = null!;

    /// <summary>
    /// Secure random token sent via email for verification.
    /// </summary>
    public string Token { get; set; } = null!;

    /// <summary>
    /// UTC timestamp when the token expires (typically 1 hour after creation).
    /// </summary>
    public DateTime ExpiresAt { get; set; }

    /// <summary>
    /// Flag indicating whether this token has been consumed.
    /// Prevents token reuse attacks.
    /// </summary>
    public bool IsUsed { get; set; }

    /// <summary>
    /// UTC timestamp when the token was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    // Navigation property
    public ApplicationUser User { get; set; } = null!;
}
