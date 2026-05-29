using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PromptVault.Api.Configuration;
using PromptVault.Api.Infrastructure.AuditLogger;
using PromptVault.Contracts.Admin.Requests;
using PromptVault.Contracts.Auth.Responses;
using PromptVault.Core.Interfaces.Services;
using PromptVault.Domain.Entities;
using PromptVault.Infrastructure.Persistence;
using IRefreshTokenService = PromptVault.Infrastructure.Services.IRefreshTokenService;
using ISecurityEventService = PromptVault.Infrastructure.Services.ISecurityEventService;

namespace PromptVault.Api.Controllers;

/// <summary>
/// Admin-only local authentication controller (CS-41237)
/// Provides database-authenticated login for admin users without Auth0
/// </summary>
[ApiController]
[Route("api/admin")]
public class AdminAuthController : ControllerBase
{
    private readonly IAuditLogger _auditLogger;
    private readonly JwtSettings _jwtSettings;
    private readonly ILogger<AdminAuthController> _logger;
    private readonly ITokenService _tokenService;
    private readonly IRefreshTokenService _refreshTokenService;
    private readonly ISecurityEventService _securityEventService;
    private readonly PromptVaultDbContext _context;
    private readonly PasswordHasher<User> _passwordHasher;

    public AdminAuthController(
        IAuditLogger auditLogger,
        IOptions<JwtSettings> jwtSettings,
        ILogger<AdminAuthController> logger,
        ITokenService tokenService,
        IRefreshTokenService refreshTokenService,
        ISecurityEventService securityEventService,
        PromptVaultDbContext context)
    {
        _auditLogger = auditLogger;
        _jwtSettings = jwtSettings.Value;
        _logger = logger;
        _tokenService = tokenService;
        _refreshTokenService = refreshTokenService;
        _securityEventService = securityEventService;
        _context = context;
        _passwordHasher = new PasswordHasher<User>();
    }

    /// <summary>
    /// Admin local login - authenticates admin users against the database
    /// </summary>
    /// <param name="request">Login credentials (email and password)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>JWT token on success, error response on failure</returns>
    /// <response code="200">Login successful, returns JWT token</response>
    /// <response code="400">Invalid request (missing or malformed input)</response>
    /// <response code="401">Invalid credentials</response>
    /// <response code="403">User exists but is not an admin</response>
    /// <response code="429">Rate limit exceeded</response>
    /// <response code="503">Database unavailable</response>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Login(
        [FromBody] AdminLoginRequest request,
        CancellationToken cancellationToken)
    {
        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var userAgent = Request.Headers.UserAgent.ToString();

        try
        {
            // Validate model state
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Admin login attempt with invalid request from {IpAddress}", ipAddress);
                return BadRequest(new ProblemDetails
                {
                    Type = "/errors/bad-request",
                    Title = "Invalid Request",
                    Status = StatusCodes.Status400BadRequest,
                    Detail = "Email and password are required",
                    Instance = HttpContext.Request.Path
                });
            }

            // Find user by email
            var user = await _context.Auth0Users
                .FirstOrDefaultAsync(u => u.Email == request.Email && !u.IsDeleted, cancellationToken);

            // User not found - return generic error (prevent email enumeration)
            if (user == null)
            {
                _logger.LogWarning(
                    "Admin login failed: email not found - {Email} from {IpAddress}",
                    request.Email, ipAddress);

                await LogSecurityEvent(
                    SecurityEventType.LoginFailure,
                    null,
                    ipAddress,
                    userAgent,
                    new { email = request.Email, reason = "UserNotFound" },
                    cancellationToken);

                return Unauthorized(CreateUnauthorizedResponse());
            }

            // Check if user has password hash (admin users only)
            if (string.IsNullOrEmpty(user.PasswordHash))
            {
                _logger.LogWarning(
                    "Admin login failed: no password hash for user {UserId} ({Email}) from {IpAddress}",
                    user.Id, request.Email, ipAddress);

                await LogSecurityEvent(
                    SecurityEventType.LoginFailure,
                    user.Id,
                    ipAddress,
                    userAgent,
                    new { email = request.Email, reason = "NoPasswordHash" },
                    cancellationToken);

                return Unauthorized(CreateUnauthorizedResponse());
            }

            // Verify password
            var passwordResult = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                request.Password);

            if (passwordResult == PasswordVerificationResult.Failed)
            {
                _logger.LogWarning(
                    "Admin login failed: invalid password for user {UserId} ({Email}) from {IpAddress}",
                    user.Id, request.Email, ipAddress);

                await LogSecurityEvent(
                    SecurityEventType.LoginFailure,
                    user.Id,
                    ipAddress,
                    userAgent,
                    new { email = request.Email, reason = "InvalidPassword" },
                    cancellationToken);

                return Unauthorized(CreateUnauthorizedResponse());
            }

            // Check if user has Admin role
            var roles = user.GetRoles();
            if (!roles.Contains("Admin"))
            {
                _logger.LogWarning(
                    "Admin login denied: user {UserId} ({Email}) is not an admin, from {IpAddress}",
                    user.Id, request.Email, ipAddress);

                await LogSecurityEvent(
                    SecurityEventType.UnauthorizedAccessAttempt,
                    user.Id,
                    ipAddress,
                    userAgent,
                    new { email = request.Email, reason = "NotAdmin", roles = roles },
                    cancellationToken);

                return StatusCode(StatusCodes.Status403Forbidden, new ProblemDetails
                {
                    Type = "/errors/forbidden",
                    Title = "Access Denied",
                    Status = StatusCodes.Status403Forbidden,
                    Detail = "Access denied. Admin privileges required.",
                    Instance = HttpContext.Request.Path
                });
            }

            // Check if user is suspended
            if (user.IsSuspended)
            {
                _logger.LogWarning(
                    "Admin login denied: user {UserId} ({Email}) is suspended, from {IpAddress}",
                    user.Id, request.Email, ipAddress);

                await LogSecurityEvent(
                    SecurityEventType.UnauthorizedAccessAttempt,
                    user.Id,
                    ipAddress,
                    userAgent,
                    new { email = request.Email, reason = "Suspended" },
                    cancellationToken);

                return Unauthorized(CreateUnauthorizedResponse("Account is suspended"));
            }

            // Check if user is active
            if (!user.IsActive)
            {
                _logger.LogWarning(
                    "Admin login denied: user {UserId} ({Email}) is inactive, from {IpAddress}",
                    user.Id, request.Email, ipAddress);

                return Unauthorized(CreateUnauthorizedResponse());
            }

            // Generate JWT access token
            var (accessToken, expiresAt) = _tokenService.GenerateAccessToken(user, roles);
            var refreshToken = _tokenService.GenerateRefreshToken();

            // Store refresh token in database
            await _refreshTokenService.CreateAsync(
                user.Id,
                refreshToken,
                ipAddress,
                _jwtSettings.RefreshTokenExpiryDays,
                cancellationToken);

            // Set refresh token in HTTP-only cookie
            Response.Cookies.Append("refreshToken", refreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddDays(_jwtSettings.RefreshTokenExpiryDays)
            });

            // Update last login
            user.LastLoginAt = DateTime.UtcNow;
            await _context.SaveChangesAsync(cancellationToken);

            // Log successful login
            _logger.LogInformation(
                "Admin login successful for user {UserId} ({Email}) from {IpAddress}",
                user.Id, request.Email, ipAddress);

            await LogSecurityEvent(
                SecurityEventType.LoginSuccess,
                user.Id,
                ipAddress,
                userAgent,
                new { email = user.Email, provider = "LocalAdmin" },
                cancellationToken);

            await _auditLogger.LogAsync(
                "AdminLocalLogin",
                user.Id,
                sessionId: null,
                promptId: null,
                metadata: new { email = user.Email, ipAddress });

            // Return response matching Auth0 login response structure
            return Ok(new LoginResponse
            {
                AccessToken = accessToken,
                ExpiresAt = expiresAt,
                TokenType = "Bearer",
                User = new Contracts.Auth.Responses.UserInfo
                {
                    Id = user.Id,
                    Email = user.Email,
                    DisplayName = user.DisplayName,
                    EmailVerified = user.EmailConfirmed,
                    Roles = roles.ToArray()
                }
            });
        }
        catch (OperationCanceledException)
        {
            _logger.LogWarning("Admin login cancelled from {IpAddress}", ipAddress);
            throw;
        }
        catch (Exception ex) when (ex is Microsoft.Data.Sqlite.SqliteException or
                                    Npgsql.NpgsqlException or
                                    Microsoft.EntityFrameworkCore.DbUpdateException)
        {
            _logger.LogError(ex, "Database error during admin login from {IpAddress}", ipAddress);

            return StatusCode(StatusCodes.Status503ServiceUnavailable, new ProblemDetails
            {
                Type = "/errors/service-unavailable",
                Title = "Service Unavailable",
                Status = StatusCodes.Status503ServiceUnavailable,
                Detail = "Service temporarily unavailable. Please try again later.",
                Instance = HttpContext.Request.Path
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during admin login from {IpAddress}", ipAddress);

            return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
            {
                Type = "/errors/internal-server-error",
                Title = "Internal Server Error",
                Status = StatusCodes.Status500InternalServerError,
                Detail = "Login failed. Please contact support.",
                Instance = HttpContext.Request.Path
            });
        }
    }

    private ProblemDetails CreateUnauthorizedResponse(string? detail = null)
    {
        return new ProblemDetails
        {
            Type = "/errors/unauthorized",
            Title = "Unauthorized",
            Status = StatusCodes.Status401Unauthorized,
            Detail = detail ?? "Invalid email or password",
            Instance = HttpContext.Request.Path
        };
    }

    private async Task LogSecurityEvent(
        SecurityEventType eventType,
        string? userId,
        string ipAddress,
        string userAgent,
        object metadata,
        CancellationToken cancellationToken)
    {
        try
        {
            var severity = eventType switch
            {
                SecurityEventType.LoginSuccess => SecurityEventSeverity.Info,
                SecurityEventType.LoginFailure => SecurityEventSeverity.Warning,
                SecurityEventType.UnauthorizedAccessAttempt => SecurityEventSeverity.Warning,
                _ => SecurityEventSeverity.Info
            };

            await _securityEventService.LogEventAsync(
                eventType,
                userId,
                ipAddress,
                userAgent,
                metadata,
                isSuspicious: false,
                severity,
                cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to log security event for admin login");
            // Don't fail the login due to logging errors
        }
    }
}
