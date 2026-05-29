using Microsoft.AspNetCore.Mvc;
using PromptVault.Contracts.Common.Responses;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Api.Controllers;

/// <summary>
/// Health check endpoint for monitoring and readiness probes
/// </summary>
[ApiController]
[Route("api/v2/[controller]")]
public class HealthController : ControllerBase
{
    private readonly PromptVaultDbContext _dbContext;
    private readonly ILogger<HealthController> _logger;

    public HealthController(PromptVaultDbContext dbContext, ILogger<HealthController> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    /// <summary>
    /// Check API and database health
    /// </summary>
    /// <returns>Health status including database connectivity</returns>
    /// <response code="200">Service is healthy</response>
    /// <response code="503">Service is unhealthy</response>
    [HttpGet]
    [ProducesResponseType(typeof(HealthCheckResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(HealthCheckResponse), StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> GetHealth()
    {
        var checks = new Dictionary<string, ComponentHealthCheck>();

        try
        {
            // Check database connectivity
            await _dbContext.Database.CanConnectAsync();
            checks["database"] = new ComponentHealthCheck
            {
                Status = "healthy",
                ResponseTime = "OK"
            };

            var response = new HealthCheckResponse
            {
                Status = "healthy",
                Timestamp = DateTime.UtcNow,
                Checks = checks
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database health check failed");
            checks["database"] = new ComponentHealthCheck
            {
                Status = "unhealthy",
                Error = ex.Message
            };

            var response = new HealthCheckResponse
            {
                Status = "unhealthy",
                Timestamp = DateTime.UtcNow,
                Checks = checks
            };

            return StatusCode(StatusCodes.Status503ServiceUnavailable, response);
        }
    }
}
