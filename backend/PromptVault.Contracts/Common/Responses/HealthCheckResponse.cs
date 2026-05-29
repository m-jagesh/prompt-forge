namespace PromptVault.Contracts.Common.Responses;

/// <summary>
/// Health check response
/// </summary>
public class HealthCheckResponse
{
    /// <summary>
    /// Overall health status
    /// </summary>
    public required string Status { get; init; }

    /// <summary>
    /// Timestamp of health check
    /// </summary>
    public required DateTime Timestamp { get; init; }

    /// <summary>
    /// Individual component health checks
    /// </summary>
    public required Dictionary<string, ComponentHealthCheck> Checks { get; init; }
}

/// <summary>
/// Individual component health check details
/// </summary>
public class ComponentHealthCheck
{
    /// <summary>
    /// Component health status (healthy, unhealthy, degraded)
    /// </summary>
    public required string Status { get; init; }

    /// <summary>
    /// Response time or additional details
    /// </summary>
    public string? ResponseTime { get; init; }

    /// <summary>
    /// Error message if unhealthy
    /// </summary>
    public string? Error { get; init; }
}
