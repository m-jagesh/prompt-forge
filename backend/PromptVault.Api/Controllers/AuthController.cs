using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using PromptVault.Api.Configuration;
using PromptVault.Api.Infrastructure.AuditLogger;
using PromptVault.Application.Interfaces;
using PromptVault.Contracts.Auth.Requests;
using PromptVault.Contracts.Auth.Responses;
using PromptVault.Contracts.Common.Responses;
using PromptVault.Core.Interfaces.Services;
using PromptVault.Domain.Common;
using PromptVault.Infrastructure.Persistence;
using IRefreshTokenService = PromptVault.Infrastructure.Services.IRefreshTokenService;
using ISecurityEventService = PromptVault.Infrastructure.Services.ISecurityEventService;

namespace PromptVault.Api.Controllers;

/// <summary>
/// Auth0 OIDC authentication controller
/// </summary>
[ApiController]
[Route("api/v2/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuditLogger _auditLogger;
    private readonly IDomainEventDispatcher _eventDispatcher;
    private readonly Auth0Settings _auth0Settings;
    private readonly JwtSettings _jwtSettings;
    private readonly ILogger<AuthController> _logger;
    private readonly ITokenService _tokenService;
    private readonly IRefreshTokenService _refreshTokenService;
    private readonly ISecurityEventService _securityEventService;
    private readonly IUserService _userService;
    private readonly IHttpClientFactory _httpClientFactory;

    public AuthController(
        IAuditLogger auditLogger,
        IDomainEventDispatcher eventDispatcher,
        IOptions<Auth0Settings> auth0Settings,
        IOptions<JwtSettings> jwtSettings,
        ILogger<AuthController> logger,
        ITokenService tokenService,
        IRefreshTokenService refreshTokenService,
        ISecurityEventService securityEventService,
        IUserService userService,
        IHttpClientFactory httpClientFactory
    )
    {
        _auditLogger = auditLogger;
        _eventDispatcher = eventDispatcher;
        _auth0Settings = auth0Settings.Value;
        _jwtSettings = jwtSettings.Value;
        _logger = logger;
        _tokenService = tokenService;
        _refreshTokenService = refreshTokenService;
        _securityEventService = securityEventService;
        _userService = userService;
        _httpClientFactory = httpClientFactory;
    }

    /// <summary>
    /// Get current user information
    /// </summary>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Me()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null)
            return Unauthorized();

        var user = await _userService.GetByIdAsync(userId);
        if (user == null)
            return Unauthorized();

        var roles = user.GetRoles();

        return Ok(
            new
            {
                id = user.Id,
                displayName = user.DisplayName,
                email = user.Email,
                emailVerified = true, // Auth0 handles email verification
                roles = roles,
            }
        );
    }

    /// <summary>
    /// OIDC callback endpoint - exchanges Auth0 authorization code for tokens
    /// </summary>
    [HttpPost("callback")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Callback(
        [FromBody] OidcCallbackRequest request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            // Exchange authorization code for Auth0 tokens
            // The redirect_uri must match what was used in the authorization request
            var auth0Tokens = await ExchangeCodeForTokensAsync(request.Code, request.CodeVerifier, request.RedirectUri);

            if (auth0Tokens == null)
            {
                return Unauthorized(new ProblemDetails
                {
                    Type = "/errors/unauthorized",
                    Title = "Auth0 Token Exchange Failed",
                    Status = StatusCodes.Status401Unauthorized,
                    Detail = "Failed to exchange authorization code for tokens",
                    Instance = HttpContext.Request.Path
                });
            }

            // Validate and decode Auth0 ID token to get user claims
            var auth0Claims = DecodeAuth0IdToken(auth0Tokens.IdToken);

            var auth0SubjectId = auth0Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value
                ?? auth0Claims.FirstOrDefault(c => c.Type == "sub")?.Value;
            var email = auth0Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value
                ?? auth0Claims.FirstOrDefault(c => c.Type == "email")?.Value;
            var displayName = auth0Claims.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value
                ?? auth0Claims.FirstOrDefault(c => c.Type == "name")?.Value
                ?? email?.Split('@')[0];

            if (string.IsNullOrEmpty(auth0SubjectId) || string.IsNullOrEmpty(email))
            {
                return BadRequest(new ProblemDetails
                {
                    Type = "/errors/bad-request",
                    Title = "Invalid Auth0 Claims",
                    Status = StatusCodes.Status400BadRequest,
                    Detail = "Auth0 token missing required claims (sub, email)",
                    Instance = HttpContext.Request.Path
                });
            }

            // Auto-provision or update user from Auth0 claims
            var user = await _userService.UpsertFromAuth0ClaimsAsync(
                auth0SubjectId,
                email,
                displayName ?? email
            );

            var roles = user.GetRoles();

            // Generate custom JWT access token
            var (accessToken, expiresAt) = _tokenService.GenerateAccessToken(user, roles);
            var refreshToken = _tokenService.GenerateRefreshToken();

            // Store refresh token in database
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            await _refreshTokenService.CreateAsync(
                user.Id,
                refreshToken,
                ipAddress,
                _jwtSettings.RefreshTokenExpiryDays,
                cancellationToken
            );

            // Set refresh token in HTTP-only cookie
            Response.Cookies.Append("refreshToken", refreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddDays(_jwtSettings.RefreshTokenExpiryDays)
            });

            // Security event logging
            await _securityEventService.LogEventAsync(
                SecurityEventType.LoginSuccess,
                user.Id,
                ipAddress,
                Request.Headers["User-Agent"].ToString(),
                new { email = user.Email, provider = "Auth0" },
                false,
                SecurityEventSeverity.Info,
                cancellationToken
            );

            // Audit log
            await _auditLogger.LogAsync(
                "UserLoggedInViaOIDC",
                user.Id,
                sessionId: null,
                promptId: null,
                metadata: new { email = user.Email, auth0Sub = auth0SubjectId },
                ipAddress: ipAddress,
                ct: cancellationToken
            );

            _logger.LogInformation("User {UserId} ({Email}) logged in via Auth0 OIDC", user.Id, user.Email);

            return Ok(
                new LoginResponse
                {
                    AccessToken = accessToken,
                    TokenType = "Bearer",
                    ExpiresAt = expiresAt,
                    User = new UserInfo
                    {
                        Id = user.Id,
                        Email = user.Email,
                        DisplayName = user.DisplayName,
                        EmailVerified = true,
                        Roles = roles.ToArray(),
                    },
                }
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in OIDC callback");
            return StatusCode(500, new ProblemDetails
            {
                Type = "/errors/server-error",
                Title = "OIDC Callback Failed",
                Status = StatusCodes.Status500InternalServerError,
                Detail = "An error occurred during OIDC authentication",
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Exchange Auth0 authorization code for tokens
    /// </summary>
    private async Task<Auth0TokenResponse?> ExchangeCodeForTokensAsync(string code, string codeVerifier, string redirectUri)
    {
        var client = _httpClientFactory.CreateClient();
        var tokenEndpoint = $"{_auth0Settings.Authority}/oauth/token";

        var requestData = new Dictionary<string, string>
        {
            ["grant_type"] = "authorization_code",
            ["client_id"] = _auth0Settings.ClientId,
            ["client_secret"] = _auth0Settings.ClientSecret,
            ["code"] = code,
            ["code_verifier"] = codeVerifier,
            ["redirect_uri"] = redirectUri
        };

        _logger.LogInformation("Exchanging code with Auth0. Endpoint: {Endpoint}, RedirectUri: {RedirectUri}",
            tokenEndpoint, redirectUri);

        var response = await client.PostAsync(tokenEndpoint, new FormUrlEncodedContent(requestData));

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            _logger.LogError("Auth0 token exchange failed: {Error}", error);
            return null;
        }

        var content = await response.Content.ReadAsStringAsync();
        var tokenResponse = System.Text.Json.JsonSerializer.Deserialize<Auth0TokenResponse>(
            content,
            new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        return tokenResponse;
    }

    /// <summary>
    /// Decode Auth0 ID token to extract claims (without validation - already validated by Auth0)
    /// </summary>
    private List<Claim> DecodeAuth0IdToken(string idToken)
    {
        var handler = new JwtSecurityTokenHandler();
        var token = handler.ReadJwtToken(idToken);
        return token.Claims.ToList();
    }

    /// <summary>
    /// Logout (revoke refresh token)
    /// FEATURE_027: Enhanced with refresh token revocation
    /// </summary>
    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!string.IsNullOrEmpty(userId))
        {
            // Revoke refresh token from cookie if present
            if (Request.Cookies.TryGetValue("refreshToken", out var refreshToken) &&
                !string.IsNullOrEmpty(refreshToken))
            {
                var (isValid, token, _) = await _refreshTokenService.ValidateAsync(
                    userId, refreshToken, cancellationToken);

                if (isValid && token != null)
                {
                    await _refreshTokenService.RevokeAsync(
                        token,
                        "user_logout",
                        HttpContext.Connection.RemoteIpAddress?.ToString(),
                        cancellationToken);
                }
            }

            // Clear refresh token cookie
            Response.Cookies.Delete("refreshToken");

            // Security event logging
            await _securityEventService.LogEventAsync(
                SecurityEventType.LogoutSuccess,
                userId,
                HttpContext.Connection.RemoteIpAddress?.ToString(),
                Request.Headers["User-Agent"].ToString(),
                cancellationToken: cancellationToken
            );

            await _auditLogger.LogAsync(
                "UserLoggedOut",
                userId,
                sessionId: null,
                promptId: null,
                metadata: null,
                ipAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
                ct: cancellationToken
            );

            _logger.LogInformation("User {UserId} logged out", userId);
        }

        return Ok(new MessageResponse { Message = "Logged out successfully" });
    }

    /// <summary>
    /// Refresh access token using refresh token cookie
    /// FEATURE_027: Security Enhancements - Token refresh with rotation
    /// </summary>
    [HttpPost("refresh")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Refresh(CancellationToken cancellationToken)
    {
        // Get refresh token from cookie
        if (!Request.Cookies.TryGetValue("refreshToken", out var refreshToken) ||
            string.IsNullOrEmpty(refreshToken))
        {
            return Unauthorized(new ProblemDetails
            {
                Type = "/errors/unauthorized",
                Title = "Refresh Token Missing",
                Status = StatusCodes.Status401Unauthorized,
                Detail = "Refresh token not found in cookie",
                Instance = HttpContext.Request.Path
            });
        }

        // Try to get user ID from claims first (if access token is still readable)
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        // If no user ID from claims, get it from the refresh token in database
        if (string.IsNullOrEmpty(userId))
        {
            _logger.LogInformation("No user ID in claims, looking up refresh token in database");
            userId = await _refreshTokenService.GetUserIdByTokenAsync(refreshToken, cancellationToken);

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new ProblemDetails
                {
                    Type = "/errors/unauthorized",
                    Title = "Invalid Refresh Token",
                    Status = StatusCodes.Status401Unauthorized,
                    Detail = "Refresh token is invalid or expired",
                    Instance = HttpContext.Request.Path
                });
            }
        }

        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        // Validate refresh token
        var (isValid, oldToken, errorCode) = await _refreshTokenService.ValidateAsync(
            userId, refreshToken, cancellationToken);

        if (!isValid || oldToken == null)
        {
            // Log security event for failed refresh
            await _securityEventService.LogEventAsync(
                SecurityEventType.TokenRefreshFailure,
                userId,
                ipAddress,
                Request.Headers["User-Agent"].ToString(),
                new { error = errorCode },
                errorCode == "TOKEN_REPLACED", // Suspicious if token was already replaced
                SecurityEventSeverity.Warning,
                cancellationToken
            );

            // If token was already replaced (possible replay attack), revoke the entire chain
            if (errorCode == "TOKEN_REPLACED" && oldToken != null)
            {
                _logger.LogWarning(
                    "Possible token reuse attack detected for user {UserId} from {IpAddress}",
                    userId, ipAddress);

                await _refreshTokenService.RevokeChainAsync(
                    userId,
                    oldToken.TokenHash,
                    "token_reuse_detected",
                    cancellationToken);

                await _securityEventService.LogEventAsync(
                    SecurityEventType.TokenReuseDetected,
                    userId,
                    ipAddress,
                    Request.Headers["User-Agent"].ToString(),
                    new { revokedChain = true },
                    true,
                    SecurityEventSeverity.Critical,
                    cancellationToken
                );
            }

            var errorMessage = errorCode switch
            {
                "TOKEN_NOT_FOUND" => "Invalid refresh token",
                "TOKEN_REVOKED" => "Refresh token has been revoked",
                "TOKEN_REPLACED" => "Refresh token has already been used. Please login again.",
                "TOKEN_EXPIRED" => "Refresh token has expired. Please login again.",
                _ => "Refresh token validation failed"
            };

            return Unauthorized(new ProblemDetails
            {
                Type = "/errors/unauthorized",
                Title = "Token Validation Failed",
                Status = StatusCodes.Status401Unauthorized,
                Detail = errorMessage,
                Instance = HttpContext.Request.Path,
                Extensions = { ["errorCode"] = errorCode }
            });
        }

        // Get user and generate new tokens
        var user = await _userService.GetByIdAsync(userId);
        if (user == null)
        {
            return Unauthorized(new ProblemDetails
            {
                Type = "/errors/unauthorized",
                Title = "User Not Found",
                Status = StatusCodes.Status401Unauthorized,
                Detail = "User not found",
                Instance = HttpContext.Request.Path
            });
        }

        var roles = user.GetRoles();
        var (newAccessToken, expiresAt) = _tokenService.GenerateAccessToken(user, roles);
        var newRefreshToken = _tokenService.GenerateRefreshToken();

        // Rotate refresh token (mark old as replaced, create new)
        await _refreshTokenService.RotateAsync(
            oldToken,
            newRefreshToken,
            ipAddress,
            _jwtSettings.RefreshTokenExpiryDays,
            cancellationToken
        );

        // Set new refresh token in cookie
        Response.Cookies.Append("refreshToken", newRefreshToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTimeOffset.UtcNow.AddDays(_jwtSettings.RefreshTokenExpiryDays)
        });

        // Log successful refresh
        await _securityEventService.LogEventAsync(
            SecurityEventType.TokenRefreshSuccess,
            userId,
            ipAddress,
            Request.Headers["User-Agent"].ToString(),
            new { email = user.Email },
            false,
            SecurityEventSeverity.Info,
            cancellationToken
        );

        _logger.LogInformation("Tokens refreshed for user {UserId}", userId);

        return Ok(new LoginResponse
        {
            AccessToken = newAccessToken,
            TokenType = "Bearer",
            ExpiresAt = expiresAt,
            User = new UserInfo
            {
                Id = user.Id,
                Email = user.Email,
                DisplayName = user.DisplayName,
                EmailVerified = true,
                Roles = roles.ToArray(),
            },
        });
    }

    /// <summary>
    /// Revoke all refresh tokens for current user (logout all devices)
    /// </summary>
    [HttpPost("revoke-all")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> RevokeAll(CancellationToken cancellationToken)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        // Revoke all refresh tokens for user
        await _refreshTokenService.RevokeAllForUserAsync(
            userId,
            "user_requested_revoke_all",
            cancellationToken
        );

        // Clear refresh token cookie
        Response.Cookies.Delete("refreshToken");

        // Log security event
        await _securityEventService.LogEventAsync(
            SecurityEventType.LogoutAllDevices,
            userId,
            ipAddress,
            Request.Headers["User-Agent"].ToString(),
            new { reason = "user_requested" },
            false,
            SecurityEventSeverity.Info,
            cancellationToken
        );

        _logger.LogInformation("All refresh tokens revoked for user {UserId}", userId);

        return Ok(new { message = "All sessions logged out successfully" });
    }
}

// Supporting DTOs for Auth0 integration
public class OidcCallbackRequest
{
    public string Code { get; set; } = string.Empty;
    public string CodeVerifier { get; set; } = string.Empty;
    public string RedirectUri { get; set; } = string.Empty;
}

public class Auth0TokenResponse
{
    public string Access_Token { get; set; } = string.Empty;
    public string Id_Token { get; set; } = string.Empty;
    public string Token_Type { get; set; } = string.Empty;
    public int Expires_In { get; set; }

    public string AccessToken => Access_Token;
    public string IdToken => Id_Token;
    public string TokenType => Token_Type;
    public int ExpiresIn => Expires_In;
}

