using System.ComponentModel.DataAnnotations;

namespace PromptVault.Api.Configuration;

/// <summary>
/// Configuration settings for JWT authentication.
/// </summary>
public class JwtSettings
{
    /// <summary>
    /// Gets or sets the signing key used to sign JWT tokens.
    /// </summary>
    [Required(ErrorMessage = "JWT SigningKey is required")]
    [MinLength(32, ErrorMessage = "JWT SigningKey must be at least 32 characters long")]
    public string SigningKey { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the issuer of JWT tokens.
    /// </summary>
    [Required(ErrorMessage = "JWT Issuer is required")]
    public string Issuer { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the audience for JWT tokens.
    /// </summary>
    [Required(ErrorMessage = "JWT Audience is required")]
    public string Audience { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the access token expiration time in minutes.
    /// Default is 15 minutes.
    /// </summary>
    [Range(1, 1440, ErrorMessage = "AccessTokenExpiryMinutes must be between 1 and 1440 (24 hours)")]
    public int AccessTokenExpiryMinutes { get; set; } = 15;

    /// <summary>
    /// Gets or sets the refresh token expiration time in days.
    /// Default is 7 days.
    /// </summary>
    [Range(1, 90, ErrorMessage = "RefreshTokenExpiryDays must be between 1 and 90 days")]
    public int RefreshTokenExpiryDays { get; set; } = 7;

    /// <summary>
    /// Gets or sets the absolute session timeout in days.
    /// After this time, user must re-authenticate regardless of activity.
    /// Default is 30 days. FEATURE_027: Authentication improvements.
    /// </summary>
    [Range(1, 365, ErrorMessage = "AbsoluteSessionTimeoutDays must be between 1 and 365 days")]
    public int AbsoluteSessionTimeoutDays { get; set; } = 30;

    /// <summary>
    /// Gets or sets the sliding session timeout in minutes.
    /// Session extends by this amount on each request.
    /// Default is 20 minutes. FEATURE_027: Authentication improvements.
    /// </summary>
    [Range(5, 240, ErrorMessage = "SlidingSessionTimeoutMinutes must be between 5 and 240 minutes")]
    public int SlidingSessionTimeoutMinutes { get; set; } = 20;

    /// <summary>
    /// Gets or sets whether to require HTTPS for token validation.
    /// Default is false for development, should be true in production.
    /// </summary>
    public bool RequireHttpsMetadata { get; set; } = false;

    /// <summary>
    /// Gets or sets the clock skew for token expiration validation in minutes.
    /// Default is 1 minute.
    /// </summary>
    [Range(0, 10, ErrorMessage = "ClockSkewMinutes must be between 0 and 10")]
    public int ClockSkewMinutes { get; set; } = 1;
}
