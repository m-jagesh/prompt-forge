using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Infrastructure.Services;

/// <summary>
/// Service for refresh token operations
/// FEATURE_027: Security Enhancements - Authentication Improvements
/// </summary>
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
    /// Get user ID from refresh token value (for refresh endpoint when JWT is expired)
    /// </summary>
    Task<string?> GetUserIdByTokenAsync(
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

/// <summary>
/// Implementation of refresh token service
/// </summary>
public class RefreshTokenService : IRefreshTokenService
{
    private readonly PromptVaultDbContext _context;
    private readonly ILogger<RefreshTokenService> _logger;

    public RefreshTokenService(
        PromptVaultDbContext context,
        ILogger<RefreshTokenService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<RefreshToken> CreateAsync(
        string userId,
        string tokenValue,
        string ipAddress,
        int expirationDays,
        CancellationToken cancellationToken = default)
    {
        var tokenHash = HashToken(tokenValue);

        var refreshToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            TokenHash = tokenHash,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddDays(expirationDays),
            CreatedByIp = ipAddress,
        };

        await _context.RefreshTokens.AddAsync(refreshToken, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Refresh token created for user {UserId}, expires {ExpiresAt}",
            userId, refreshToken.ExpiresAt);

        return refreshToken;
    }

    public async Task<(bool IsValid, RefreshToken? Token, string? ErrorCode)> ValidateAsync(
        string userId,
        string tokenValue,
        CancellationToken cancellationToken = default)
    {
        var tokenHash = HashToken(tokenValue);

        var token = await _context.RefreshTokens
            .FirstOrDefaultAsync(
                t => t.UserId == userId && t.TokenHash == tokenHash,
                cancellationToken);

        if (token == null)
        {
            _logger.LogWarning("Refresh token not found for user {UserId}", userId);
            return (false, null, "TOKEN_NOT_FOUND");
        }

        // Check if token was revoked
        if (token.RevokedAt != null)
        {
            _logger.LogWarning(
                "Revoked refresh token used for user {UserId}, reason: {Reason}",
                userId, token.RevokedReason);
            return (false, token, "TOKEN_REVOKED");
        }

        // Check if token was already replaced (possible replay attack)
        if (token.ReplacedByTokenHash != null)
        {
            _logger.LogWarning(
                "Replaced refresh token used for user {UserId} - possible token reuse attack",
                userId);
            return (false, token, "TOKEN_REPLACED");
        }

        // Check if token expired
        if (token.ExpiresAt <= DateTime.UtcNow)
        {
            _logger.LogWarning("Expired refresh token used for user {UserId}", userId);
            return (false, token, "TOKEN_EXPIRED");
        }

        return (true, token, null);
    }

    /// <summary>
    /// Get user ID from refresh token value without requiring prior user identification
    /// Used for refresh endpoint when access token is completely expired
    /// </summary>
    public async Task<string?> GetUserIdByTokenAsync(
        string tokenValue,
        CancellationToken cancellationToken = default)
    {
        var tokenHash = HashToken(tokenValue);

        var token = await _context.RefreshTokens
            .AsNoTracking()
            .FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash, cancellationToken);

        // Return user ID if token exists and is active
        return token?.IsActive == true ? token.UserId : null;
    }

    public async Task<RefreshToken> RotateAsync(
        RefreshToken oldToken,
        string newTokenValue,
        string ipAddress,
        int expirationDays,
        CancellationToken cancellationToken = default)
    {
        var newTokenHash = HashToken(newTokenValue);

        // Mark old token as replaced
        oldToken.ReplacedByTokenHash = newTokenHash;
        oldToken.ReplacedAt = DateTime.UtcNow;
        _context.RefreshTokens.Update(oldToken);

        // Create new token
        var newToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = oldToken.UserId,
            TokenHash = newTokenHash,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddDays(expirationDays),
            CreatedByIp = ipAddress,
            ReplacesTokenHash = oldToken.TokenHash, // Link to previous token
        };

        await _context.RefreshTokens.AddAsync(newToken, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Refresh token rotated for user {UserId}",
            oldToken.UserId);

        return newToken;
    }

    public async Task RevokeAsync(
        RefreshToken token,
        string reason,
        string? ipAddress = null,
        CancellationToken cancellationToken = default)
    {
        token.RevokedAt = DateTime.UtcNow;
        token.RevokedReason = reason;
        token.RevokedByIp = ipAddress;

        _context.RefreshTokens.Update(token);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Refresh token revoked for user {UserId}, reason: {Reason}",
            token.UserId, reason);
    }

    public async Task RevokeChainAsync(
        string userId,
        string tokenHash,
        string reason,
        CancellationToken cancellationToken = default)
    {
        // Find all tokens in the chain (replacement family)
        var tokens = await _context.RefreshTokens
            .Where(t => t.UserId == userId &&
                       (t.TokenHash == tokenHash ||
                        t.ReplacedByTokenHash == tokenHash ||
                        t.ReplacesTokenHash == tokenHash))
            .ToListAsync(cancellationToken);

        foreach (var token in tokens)
        {
            if (token.RevokedAt == null)
            {
                token.RevokedAt = DateTime.UtcNow;
                token.RevokedReason = reason;
            }
        }

        if (tokens.Any())
        {
            _context.RefreshTokens.UpdateRange(tokens);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogWarning(
                "Revoked token chain for user {UserId}, {Count} tokens revoked, reason: {Reason}",
                userId, tokens.Count, reason);
        }
    }

    public async Task RevokeAllForUserAsync(
        string userId,
        string reason,
        CancellationToken cancellationToken = default)
    {
        var tokens = await _context.RefreshTokens
            .Where(t => t.UserId == userId && t.RevokedAt == null)
            .ToListAsync(cancellationToken);

        foreach (var token in tokens)
        {
            token.RevokedAt = DateTime.UtcNow;
            token.RevokedReason = reason;
        }

        if (tokens.Any())
        {
            _context.RefreshTokens.UpdateRange(tokens);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "Revoked all tokens for user {UserId}, {Count} tokens revoked, reason: {Reason}",
                userId, tokens.Count, reason);
        }
    }

    public async Task<int> DeleteExpiredTokensAsync(CancellationToken cancellationToken = default)
    {
        var cutoffDate = DateTime.UtcNow.AddDays(-90); // Keep expired tokens for 90 days

        var expiredTokens = await _context.RefreshTokens
            .Where(t => t.ExpiresAt < cutoffDate)
            .ToListAsync(cancellationToken);

        if (expiredTokens.Any())
        {
            _context.RefreshTokens.RemoveRange(expiredTokens);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "Deleted {Count} expired refresh tokens",
                expiredTokens.Count);
        }

        return expiredTokens.Count;
    }

    /// <summary>
    /// Hash token value using SHA256
    /// </summary>
    private static string HashToken(string token)
    {
        using var sha256 = SHA256.Create();
        var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(token));
        return Convert.ToBase64String(hash);
    }
}
