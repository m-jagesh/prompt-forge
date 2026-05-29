namespace PromptVault.Core.Interfaces.Services;

/// <summary>
/// Service for handling password reset operations.
/// </summary>
public interface IPasswordResetService
{
    /// <summary>
    /// Initiates password reset flow by generating token and sending email.
    /// Returns 202 regardless of whether email exists (no user enumeration).
    /// </summary>
    /// <param name="email">Email address requesting password reset</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>
    /// Success: true if operation completed (even if email doesn't exist)
    /// RateLimited: true if rate limit exceeded
    /// RetryAfter: DateTime when retry is allowed (if rate limited)
    /// </returns>
    Task<(bool Success, bool RateLimited, DateTime? RetryAfter)> RequestPasswordResetAsync(
        string email,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Confirms password reset with token and updates password.
    /// </summary>
    /// <param name="token">Reset token from email</param>
    /// <param name="newPassword">New password (must comply with password policy)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>
    /// Success: true if password updated successfully
    /// ErrorCode: Error code if failed (TokenExpired, TokenInvalid, TokenAlreadyUsed, PasswordPolicy)
    /// ErrorMessage: Human-readable error message
    /// </returns>
    Task<(bool Success, string? ErrorCode, string? ErrorMessage)> ConfirmPasswordResetAsync(
        string token,
        string newPassword,
        CancellationToken cancellationToken = default
    );
}
