namespace PromptVault.Contracts.Auth.Requests;

/// <summary>
/// Request model for token refresh (FR-004)
/// Note: Refresh token is read from HttpOnly cookie, not request body
/// </summary>
public class RefreshTokenRequest
{
    // Empty - refresh token comes from cookie
    // This class exists for consistency and future extensibility
}
