using System.ComponentModel.DataAnnotations;

namespace PromptVault.Api.Configuration;

/// <summary>
/// Configuration settings for Auth0 OIDC authentication.
/// </summary>
public class Auth0Settings
{
    /// <summary>
    /// Gets or sets the Auth0 domain (e.g., your-tenant.auth0.com).
    /// </summary>
    [Required(ErrorMessage = "Auth0 Domain is required")]
    public string Domain { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the Auth0 Client ID for the application.
    /// </summary>
    [Required(ErrorMessage = "Auth0 ClientId is required")]
    public string ClientId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the Auth0 Client Secret for the application.
    /// </summary>
    [Required(ErrorMessage = "Auth0 ClientSecret is required")]
    public string ClientSecret { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the Auth0 API Audience (identifier for your API).
    /// </summary>
    [Required(ErrorMessage = "Auth0 Audience is required")]
    public string Audience { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the callback URL path for OIDC redirect.
    /// Default is /api/v2/auth/callback.
    /// </summary>
    public string CallbackPath { get; set; } = "/api/v2/auth/callback";

    /// <summary>
    /// Gets the full authority URL for Auth0.
    /// </summary>
    public string Authority => $"https://{Domain}";
}
