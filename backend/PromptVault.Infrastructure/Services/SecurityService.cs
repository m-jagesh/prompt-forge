using System.Net;
using Microsoft.EntityFrameworkCore;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Infrastructure.Services;

public interface ISecurityService
{
    // IP Blocking
    Task<IpBlock> AddIpBlockAsync(string ipAddress, string reason, string createdBy, DateTime? expiresAt = null, CancellationToken cancellationToken = default);
    Task<bool> RemoveIpBlockAsync(int blockId, CancellationToken cancellationToken = default);
    Task<bool> UpdateIpBlockAsync(int blockId, bool isActive, string? reason, DateTime? expiresAt, CancellationToken cancellationToken = default);
    Task<bool> IsIpBlockedAsync(string ipAddress, CancellationToken cancellationToken = default);
    Task<IpBlock?> GetIpBlockAsync(int blockId, CancellationToken cancellationToken = default);
    Task<List<IpBlock>> GetAllIpBlocksAsync(bool? activeOnly = null, CancellationToken cancellationToken = default);
    Task RecordIpBlockTriggerAsync(int blockId, CancellationToken cancellationToken = default);
    
    // Security Alerts
    Task<SecurityAlert> CreateAlertAsync(string alertType, string severity, string message, string? ipAddress = null, string? userId = null, string? userAgent = null, string? requestPath = null, string? metadata = null, CancellationToken cancellationToken = default);
    Task<SecurityAlert?> GetAlertAsync(int alertId, CancellationToken cancellationToken = default);
    Task<List<SecurityAlert>> GetAlertsAsync(string? alertType = null, string? severity = null, bool? isReviewed = null, int? limit = null, CancellationToken cancellationToken = default);
    Task<bool> ReviewAlertAsync(int alertId, string reviewedBy, string reviewNotes, CancellationToken cancellationToken = default);
    
    // Failed Login Tracking
    Task RecordFailedLoginAsync(string? ipAddress, string? userId, string? userAgent, string? requestPath, CancellationToken cancellationToken = default);
    Task<int> GetFailedLoginCountAsync(string? ipAddress = null, string? userId = null, TimeSpan? window = null, CancellationToken cancellationToken = default);
    Task<bool> CheckBruteForceAsync(string? ipAddress, string? userId, int threshold = 5, TimeSpan? window = null, CancellationToken cancellationToken = default);
    
    // Statistics
    Task<Dictionary<string, int>> GetSecurityStatsAsync(CancellationToken cancellationToken = default);
}

public class SecurityService : ISecurityService
{
    private readonly PromptVaultDbContext _context;
    private const int DefaultBruteForceThreshold = 5;
    private static readonly TimeSpan DefaultBruteForceWindow = TimeSpan.FromMinutes(15);

    public SecurityService(PromptVaultDbContext context)
    {
        _context = context;
    }

    // ============= IP BLOCKING =============

    public async Task<IpBlock> AddIpBlockAsync(string ipAddress, string reason, string createdBy, DateTime? expiresAt = null, CancellationToken cancellationToken = default)
    {
        var block = new IpBlock
        {
            IpAddress = ipAddress.Trim(),
            Reason = reason,
            IsActive = true,
            BlockType = "Manual",
            CreatedBy = createdBy,
            ExpiresAt = expiresAt,
            CreatedAt = DateTime.UtcNow,
            TriggerCount = 0
        };

        _context.IpBlocks.Add(block);
        await _context.SaveChangesAsync(cancellationToken);

        return block;
    }

    public async Task<bool> RemoveIpBlockAsync(int blockId, CancellationToken cancellationToken = default)
    {
        var block = await _context.IpBlocks.FindAsync(new object[] { blockId }, cancellationToken);
        if (block == null) return false;

        _context.IpBlocks.Remove(block);
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> UpdateIpBlockAsync(int blockId, bool isActive, string? reason, DateTime? expiresAt, CancellationToken cancellationToken = default)
    {
        var block = await _context.IpBlocks.FindAsync(new object[] { blockId }, cancellationToken);
        if (block == null) return false;

        block.IsActive = isActive;
        if (reason != null) block.Reason = reason;
        block.ExpiresAt = expiresAt;

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> IsIpBlockedAsync(string ipAddress, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var cleanIp = ipAddress.Trim();

        // Check for exact match
        var exactMatch = await _context.IpBlocks
            .Where(b => b.IsActive && b.IpAddress == cleanIp)
            .Where(b => b.ExpiresAt == null || b.ExpiresAt > now)
            .AnyAsync(cancellationToken);

        if (exactMatch) return true;

        // Check for CIDR ranges
        var cidrBlocks = await _context.IpBlocks
            .Where(b => b.IsActive && b.IpAddress.Contains("/"))
            .Where(b => b.ExpiresAt == null || b.ExpiresAt > now)
            .ToListAsync(cancellationToken);

        foreach (var block in cidrBlocks)
        {
            if (IsIpInCidrRange(cleanIp, block.IpAddress))
            {
                return true;
            }
        }

        return false;
    }

    public async Task<IpBlock?> GetIpBlockAsync(int blockId, CancellationToken cancellationToken = default)
    {
        return await _context.IpBlocks
            .Include(b => b.CreatedByUser)
            .FirstOrDefaultAsync(b => b.Id == blockId, cancellationToken);
    }

    public async Task<List<IpBlock>> GetAllIpBlocksAsync(bool? activeOnly = null, CancellationToken cancellationToken = default)
    {
        var query = _context.IpBlocks
            .Include(b => b.CreatedByUser)
            .AsQueryable();

        if (activeOnly == true)
        {
            var now = DateTime.UtcNow;
            query = query.Where(b => b.IsActive && (b.ExpiresAt == null || b.ExpiresAt > now));
        }

        return await query
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task RecordIpBlockTriggerAsync(int blockId, CancellationToken cancellationToken = default)
    {
        var block = await _context.IpBlocks.FindAsync(new object[] { blockId }, cancellationToken);
        if (block == null) return;

        block.LastTriggeredAt = DateTime.UtcNow;
        block.TriggerCount++;

        await _context.SaveChangesAsync(cancellationToken);
    }

    // ============= SECURITY ALERTS =============

    public async Task<SecurityAlert> CreateAlertAsync(string alertType, string severity, string message, string? ipAddress = null, string? userId = null, string? userAgent = null, string? requestPath = null, string? metadata = null, CancellationToken cancellationToken = default)
    {
        var alert = new SecurityAlert
        {
            AlertType = alertType,
            Severity = severity,
            Message = message,
            IpAddress = ipAddress,
            UserId = userId,
            UserAgent = userAgent,
            RequestPath = requestPath,
            Metadata = metadata,
            CreatedAt = DateTime.UtcNow,
            IsReviewed = false
        };

        _context.SecurityAlerts.Add(alert);
        await _context.SaveChangesAsync(cancellationToken);

        return alert;
    }

    public async Task<SecurityAlert?> GetAlertAsync(int alertId, CancellationToken cancellationToken = default)
    {
        return await _context.SecurityAlerts
            .Include(a => a.User)
            .Include(a => a.ReviewedByUser)
            .FirstOrDefaultAsync(a => a.Id == alertId, cancellationToken);
    }

    public async Task<List<SecurityAlert>> GetAlertsAsync(string? alertType = null, string? severity = null, bool? isReviewed = null, int? limit = null, CancellationToken cancellationToken = default)
    {
        var query = _context.SecurityAlerts
            .Include(a => a.User)
            .Include(a => a.ReviewedByUser)
            .AsQueryable();

        if (alertType != null)
            query = query.Where(a => a.AlertType == alertType);

        if (severity != null)
            query = query.Where(a => a.Severity == severity);

        if (isReviewed.HasValue)
            query = query.Where(a => a.IsReviewed == isReviewed.Value);

        query = query.OrderByDescending(a => a.CreatedAt);

        if (limit.HasValue)
            query = query.Take(limit.Value);

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<bool> ReviewAlertAsync(int alertId, string reviewedBy, string reviewNotes, CancellationToken cancellationToken = default)
    {
        var alert = await _context.SecurityAlerts.FindAsync(new object[] { alertId }, cancellationToken);
        if (alert == null) return false;

        alert.IsReviewed = true;
        alert.ReviewedBy = reviewedBy;
        alert.ReviewedAt = DateTime.UtcNow;
        alert.ReviewNotes = reviewNotes;

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }

    // ============= FAILED LOGIN TRACKING =============

    public async Task RecordFailedLoginAsync(string? ipAddress, string? userId, string? userAgent, string? requestPath, CancellationToken cancellationToken = default)
    {
        await CreateAlertAsync(
            alertType: "FailedLogin",
            severity: "Low",
            message: "Failed login attempt",
            ipAddress: ipAddress,
            userId: userId,
            userAgent: userAgent,
            requestPath: requestPath,
            cancellationToken: cancellationToken
        );

        // Check for brute force
        var isBruteForce = await CheckBruteForceAsync(ipAddress, userId, cancellationToken: cancellationToken);
        
        if (isBruteForce)
        {
            // Create critical alert
            await CreateAlertAsync(
                alertType: "BruteForce",
                severity: "Critical",
                message: $"Brute force attack detected from {ipAddress ?? userId ?? "unknown"}",
                ipAddress: ipAddress,
                userId: userId,
                userAgent: userAgent,
                requestPath: requestPath,
                cancellationToken: cancellationToken
            );

            // Auto-block IP if provided
            if (!string.IsNullOrEmpty(ipAddress))
            {
                var existingBlock = await _context.IpBlocks
                    .FirstOrDefaultAsync(b => b.IpAddress == ipAddress && b.IsActive, cancellationToken);

                if (existingBlock == null)
                {
                    await AddIpBlockAsync(
                        ipAddress: ipAddress,
                        reason: "Automatic block due to brute force attack",
                        createdBy: "System",
                        expiresAt: DateTime.UtcNow.AddHours(24),
                        cancellationToken: cancellationToken
                    );
                }
            }
        }
    }

    public async Task<int> GetFailedLoginCountAsync(string? ipAddress = null, string? userId = null, TimeSpan? window = null, CancellationToken cancellationToken = default)
    {
        var windowStart = DateTime.UtcNow - (window ?? DefaultBruteForceWindow);

        var query = _context.SecurityAlerts
            .Where(a => a.AlertType == "FailedLogin")
            .Where(a => a.CreatedAt >= windowStart);

        if (!string.IsNullOrEmpty(ipAddress))
            query = query.Where(a => a.IpAddress == ipAddress);

        if (!string.IsNullOrEmpty(userId))
            query = query.Where(a => a.UserId == userId);

        return await query.CountAsync(cancellationToken);
    }

    public async Task<bool> CheckBruteForceAsync(string? ipAddress, string? userId, int threshold = DefaultBruteForceThreshold, TimeSpan? window = null, CancellationToken cancellationToken = default)
    {
        var count = await GetFailedLoginCountAsync(ipAddress, userId, window, cancellationToken);
        return count >= threshold;
    }

    // ============= STATISTICS =============

    public async Task<Dictionary<string, int>> GetSecurityStatsAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var last24Hours = now.AddHours(-24);
        var last7Days = now.AddDays(-7);

        var stats = new Dictionary<string, int>
        {
            ["TotalIpBlocks"] = await _context.IpBlocks.CountAsync(cancellationToken),
            ["ActiveIpBlocks"] = await _context.IpBlocks
                .Where(b => b.IsActive && (b.ExpiresAt == null || b.ExpiresAt > now))
                .CountAsync(cancellationToken),
            
            ["TotalAlerts"] = await _context.SecurityAlerts.CountAsync(cancellationToken),
            ["UnreviewedAlerts"] = await _context.SecurityAlerts
                .Where(a => !a.IsReviewed)
                .CountAsync(cancellationToken),
            ["CriticalAlerts"] = await _context.SecurityAlerts
                .Where(a => a.Severity == "Critical" && !a.IsReviewed)
                .CountAsync(cancellationToken),
            
            ["FailedLogins24h"] = await _context.SecurityAlerts
                .Where(a => a.AlertType == "FailedLogin" && a.CreatedAt >= last24Hours)
                .CountAsync(cancellationToken),
            ["FailedLogins7d"] = await _context.SecurityAlerts
                .Where(a => a.AlertType == "FailedLogin" && a.CreatedAt >= last7Days)
                .CountAsync(cancellationToken),
            
            ["BruteForceAlerts24h"] = await _context.SecurityAlerts
                .Where(a => a.AlertType == "BruteForce" && a.CreatedAt >= last24Hours)
                .CountAsync(cancellationToken),
        };

        return stats;
    }

    // ============= HELPER METHODS =============

    private static bool IsIpInCidrRange(string ipAddress, string cidrRange)
    {
        try
        {
            var parts = cidrRange.Split('/');
            if (parts.Length != 2) return false;

            var rangeIp = IPAddress.Parse(parts[0]);
            var maskBits = int.Parse(parts[1]);
            var testIp = IPAddress.Parse(ipAddress);

            // Only support IPv4 for now
            if (rangeIp.AddressFamily != System.Net.Sockets.AddressFamily.InterNetwork ||
                testIp.AddressFamily != System.Net.Sockets.AddressFamily.InterNetwork)
            {
                return false;
            }

            var mask = ~(uint.MaxValue >> maskBits);
            var rangeBytes = rangeIp.GetAddressBytes();
            var testBytes = testIp.GetAddressBytes();

            var rangeInt = BitConverter.ToUInt32(rangeBytes.Reverse().ToArray(), 0);
            var testInt = BitConverter.ToUInt32(testBytes.Reverse().ToArray(), 0);

            return (rangeInt & mask) == (testInt & mask);
        }
        catch
        {
            return false;
        }
    }
}
