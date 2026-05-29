using System.ComponentModel.DataAnnotations;

namespace PromptVault.Api.Configuration;

/// <summary>
/// Configuration settings for CORS (Cross-Origin Resource Sharing).
/// </summary>
public class CorsSettings
{
    /// <summary>
    /// Gets or sets the list of allowed origins for CORS.
    /// </summary>
    [Required(ErrorMessage = "At least one allowed origin is required")]
    [MinLength(1, ErrorMessage = "At least one allowed origin must be specified")]
    public string[] AllowedOrigins { get; set; } = new[] { "http://localhost:8080" };

    /// <summary>
    /// Gets or sets the policy name.
    /// </summary>
    [Required(ErrorMessage = "CORS policy name is required")]
    public string PolicyName { get; set; } = "AllowFrontend";

    /// <summary>
    /// Gets or sets whether to allow credentials (cookies, authorization headers).
    /// </summary>
    public bool AllowCredentials { get; set; } = true;

    /// <summary>
    /// Gets or sets the list of exposed headers.
    /// </summary>
    public string[] ExposedHeaders { get; set; } = new[] { "X-Session-ID" };

    /// <summary>
    /// Gets or sets whether to allow any HTTP method.
    /// </summary>
    public bool AllowAnyMethod { get; set; } = true;

    /// <summary>
    /// Gets or sets whether to allow any HTTP header.
    /// </summary>
    public bool AllowAnyHeader { get; set; } = true;
}
