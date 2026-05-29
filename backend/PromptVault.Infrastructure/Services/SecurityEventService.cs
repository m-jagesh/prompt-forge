using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Infrastructure.Services;

/// <summary>
/// Service for logging security events
/// FEATURE_027: Security Enhancements - Authentication Improvements
/// </summary>
public interface ISecurityEventService
{
    /// <summary>
    /// Log a security event asynchronously
    /// </summary>
    Task LogEventAsync(
        SecurityEventType eventType,
        string? userId = null,
        string? ipAddress = null,
        string? userAgent = null,
        object? details = null,
        bool isSuspicious = false,
        SecurityEventSeverity severity = SecurityEventSeverity.Info,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get recent security events for a user
    /// </summary>
    Task<List<SecurityEvent>> GetUserEventsAsync(
        string userId,
        int limit = 50,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get suspicious events in time range
    /// </summary>
    Task<List<SecurityEvent>> GetSuspiciousEventsAsync(
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Count failed login attempts for user in time window
    /// </summary>
    Task<int> CountFailedLoginsAsync(
        string? userId,
        string? ipAddress,
        TimeSpan timeWindow,
        CancellationToken cancellationToken = default);
}

/// <summary>
/// Implementation of security event logging service
/// </summary>
public class SecurityEventService : ISecurityEventService
{
    private readonly PromptVaultDbContext _context;
    private readonly ILogger<SecurityEventService> _logger;

    public SecurityEventService(
        PromptVaultDbContext context,
        ILogger<SecurityEventService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task LogEventAsync(
        SecurityEventType eventType,
        string? userId = null,
        string? ipAddress = null,
        string? userAgent = null,
        object? details = null,
        bool isSuspicious = false,
        SecurityEventSeverity severity = SecurityEventSeverity.Info,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var securityEvent = new SecurityEvent
            {
                Id = Guid.NewGuid(),
                EventType = eventType,
                UserId = userId,
                IpAddress = ipAddress,
                UserAgent = userAgent,
                Details = details != null ? JsonSerializer.Serialize(details) : null,
                IsSuspicious = isSuspicious,
                Severity = severity,
                CreatedAt = DateTime.UtcNow,
            };

            await _context.Set<SecurityEvent>().AddAsync(securityEvent, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            // Also log to application logger for immediate monitoring
            var logLevel = severity switch
            {
                SecurityEventSeverity.Critical => LogLevel.Critical,
                SecurityEventSeverity.Error => LogLevel.Error,
                SecurityEventSeverity.Warning => LogLevel.Warning,
                _ => LogLevel.Information
            };

            _logger.Log(logLevel,
                "Security Event: {EventType} | User: {UserId} | IP: {IpAddress} | Suspicious: {IsSuspicious}",
                eventType, userId ?? "N/A", ipAddress ?? "N/A", isSuspicious);
        }
        catch (Exception ex)
        {
            // Don't throw - security logging should never break the application
            _logger.LogError(ex, "Failed to log security event: {EventType}", eventType);
        }
    }

    public async Task<List<SecurityEvent>> GetUserEventsAsync(
        string userId,
        int limit = 50,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<SecurityEvent>()
            .Where(e => e.UserId == userId)
            .OrderByDescending(e => e.CreatedAt)
            .Take(limit)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<SecurityEvent>> GetSuspiciousEventsAsync(
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<SecurityEvent>()
            .Where(e => e.IsSuspicious && e.CreatedAt >= from && e.CreatedAt <= to)
            .OrderByDescending(e => e.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> CountFailedLoginsAsync(
        string? userId,
        string? ipAddress,
        TimeSpan timeWindow,
        CancellationToken cancellationToken = default)
    {
        var cutoffTime = DateTime.UtcNow.Subtract(timeWindow);

        var query = _context.Set<SecurityEvent>()
            .Where(e => e.EventType == SecurityEventType.LoginFailure
                     && e.CreatedAt >= cutoffTime);

        if (!string.IsNullOrEmpty(userId))
        {
            query = query.Where(e => e.UserId == userId);
        }

        if (!string.IsNullOrEmpty(ipAddress))
        {
            query = query.Where(e => e.IpAddress == ipAddress);
        }

        return await query.CountAsync(cancellationToken);
    }
}
