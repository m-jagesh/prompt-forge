using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Core.Interfaces.Services;

/// <summary>
/// Service for managing email verification tokens and flow (FR-002, FR-014)
/// </summary>
public interface IEmailVerificationService
{
    /// <summary>
    /// Generates verification token and sends email to user
    /// </summary>
    Task<bool> SendVerificationEmailAsync(
        ApplicationUser user,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Validates verification token and confirms user email
    /// </summary>
    Task<(bool Success, string? ErrorCode, string? ErrorMessage)> VerifyEmailAsync(
        string userId,
        string token,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Resends verification email with rate limiting (max 3/hour per account)
    /// </summary>
    Task<(
        bool Success,
        string? ErrorCode,
        string? ErrorMessage,
        DateTime? RetryAfter
    )> ResendVerificationEmailAsync(string email, CancellationToken cancellationToken = default);
}
