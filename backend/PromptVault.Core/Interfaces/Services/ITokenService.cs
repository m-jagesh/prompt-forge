using PromptVault.Domain.Entities;

namespace PromptVault.Core.Interfaces.Services;

public interface ITokenService
{
    /// <summary>
    /// Generates JWT access token with expiration info
    /// </summary>
    (string Token, DateTime ExpiresAt) GenerateAccessToken(
        User user,
        IList<string> roles
    );

    /// <summary>
    /// Generates secure random refresh token
    /// </summary>
    string GenerateRefreshToken();
}
