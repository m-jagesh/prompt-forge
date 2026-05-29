using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Core.Interfaces.Services;

public interface IRefreshTokenService
{
    /// <summary>
    /// Create and persist a new refresh token
    /// </summary>
    Task<RefreshToken> CreateAsync(
        string userId,
        string tokenValue,
        string ipAddress,
        int expirationDays,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Validate a refresh token
    /// </summary>
    Task<(bool IsValid, RefreshToken? Token, string? ErrorCode)> ValidateAsync(
        string userId,
        string tokenValue,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Rotate refresh token - mark old as replaced, create new
    /// </summary>
    Task<RefreshToken> RotateAsync(
        RefreshToken oldToken,
        string newTokenValue,
        string ipAddress,
        int expirationDays,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Revoke a single refresh token
    /// </summary>
    Task RevokeAsync(
        RefreshToken token,
        string reason,
        string? ipAddress = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Revoke entire token chain (family) - used when token reuse detected
    /// </summary>
    Task RevokeChainAsync(
        string userId,
        string tokenHash,
        string reason,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Revoke all refresh tokens for a user
    /// </summary>
    Task RevokeAllForUserAsync(
        string userId,
        string reason,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Clean up expired tokens (for background job)
    /// </summary>
    Task<int> DeleteExpiredTokensAsync(CancellationToken cancellationToken = default);
}
