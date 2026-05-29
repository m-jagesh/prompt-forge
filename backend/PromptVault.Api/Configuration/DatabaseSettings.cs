using System.ComponentModel.DataAnnotations;

namespace PromptVault.Api.Configuration;

/// <summary>
/// Configuration settings for database connections.
/// </summary>
public class DatabaseSettings
{
    /// <summary>
    /// Gets or sets the connection string for the database.
    /// </summary>
    public string ConnectionString { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the database provider (SQLite or PostgreSQL).
    /// </summary>
    [Required(ErrorMessage = "Database Provider is required")]
    public string Provider { get; set; } = "SQLite";

    /// <summary>
    /// Gets or sets the maximum retry count for transient failures.
    /// </summary>
    [Range(0, 10, ErrorMessage = "MaxRetryCount must be between 0 and 10")]
    public int MaxRetryCount { get; set; } = 3;

    /// <summary>
    /// Gets or sets the maximum retry delay in seconds.
    /// </summary>
    [Range(1, 60, ErrorMessage = "MaxRetryDelaySeconds must be between 1 and 60")]
    public int MaxRetryDelaySeconds { get; set; } = 5;

    /// <summary>
    /// Gets or sets the command timeout in seconds.
    /// </summary>
    [Range(10, 300, ErrorMessage = "CommandTimeoutSeconds must be between 10 and 300")]
    public int CommandTimeoutSeconds { get; set; } = 30;

    /// <summary>
    /// Gets or sets the maximum batch size for prepared statements.
    /// </summary>
    [Range(1, 1000, ErrorMessage = "MaxBatchSize must be between 1 and 1000")]
    public int MaxBatchSize { get; set; } = 100;

    /// <summary>
    /// Gets or sets whether to enable sensitive data logging (only for development).
    /// </summary>
    public bool EnableSensitiveDataLogging { get; set; } = false;

    /// <summary>
    /// Gets or sets whether to enable detailed errors (only for development).
    /// </summary>
    public bool EnableDetailedErrors { get; set; } = false;
}
