using Microsoft.EntityFrameworkCore;
using PromptVault.Domain.Aggregates;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Infrastructure.Services;

/// <summary>
/// Service for tracking and managing user journey events
/// v1.5: User Journey Tracking (Nov 8, 2025)
/// </summary>
public class JourneyTrackingService
{
    private readonly PromptVaultDbContext _context;

    public JourneyTrackingService(PromptVaultDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Track a new journey event
    /// </summary>
    public async Task<UserJourneyEvent> TrackEventAsync(
        string sessionId,
        string? userId,
        string eventType,
        string pagePath,
        string? action = null,
        string? metadata = null,
        int? durationMs = null,
        string? referrerUrl = null)
    {
        var journeyEvent = new UserJourneyEvent
        {
            SessionId = sessionId,
            UserId = userId,
            EventType = eventType,
            PagePath = pagePath,
            Action = action,
            Metadata = metadata,
            DurationMs = durationMs,
            ReferrerUrl = referrerUrl,
            Timestamp = DateTime.UtcNow
        };

        _context.UserJourneyEvents.Add(journeyEvent);
        await _context.SaveChangesAsync();

        return journeyEvent;
    }

    /// <summary>
    /// Get events for a specific session
    /// </summary>
    public async Task<List<UserJourneyEvent>> GetSessionEventsAsync(string sessionId)
    {
        return await _context.UserJourneyEvents
            .Where(e => e.SessionId == sessionId)
            .OrderBy(e => e.Timestamp)
            .ToListAsync();
    }

    /// <summary>
    /// Get events for a specific user
    /// </summary>
    public async Task<List<UserJourneyEvent>> GetUserEventsAsync(
        string userId,
        DateTime? startDate = null,
        DateTime? endDate = null,
        int? limit = null)
    {
        var query = _context.UserJourneyEvents
            .Where(e => e.UserId == userId);

        if (startDate.HasValue)
            query = query.Where(e => e.Timestamp >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(e => e.Timestamp <= endDate.Value);

        query = query.OrderByDescending(e => e.Timestamp);

        if (limit.HasValue)
            query = query.Take(limit.Value);

        return await query.ToListAsync();
    }

    /// <summary>
    /// Get all events within a time range (admin use)
    /// </summary>
    public async Task<List<UserJourneyEvent>> GetEventsAsync(
        DateTime? startDate = null,
        DateTime? endDate = null,
        string? eventType = null,
        int? limit = 1000)
    {
        var query = _context.UserJourneyEvents.AsQueryable();

        if (startDate.HasValue)
            query = query.Where(e => e.Timestamp >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(e => e.Timestamp <= endDate.Value);

        if (!string.IsNullOrWhiteSpace(eventType))
            query = query.Where(e => e.EventType == eventType);

        query = query.OrderByDescending(e => e.Timestamp);

        if (limit.HasValue)
            query = query.Take(limit.Value);

        return await query.ToListAsync();
    }

    /// <summary>
    /// Delete events older than specified date (data retention)
    /// </summary>
    public async Task<int> DeleteOldEventsAsync(DateTime olderThan)
    {
        var events = await _context.UserJourneyEvents
            .Where(e => e.Timestamp < olderThan)
            .ToListAsync();

        _context.UserJourneyEvents.RemoveRange(events);
        return await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Get unique session count for a date range
    /// </summary>
    public async Task<int> GetSessionCountAsync(DateTime startDate, DateTime endDate)
    {
        return await _context.UserJourneyEvents
            .Where(e => e.Timestamp >= startDate && e.Timestamp <= endDate)
            .Select(e => e.SessionId)
            .Distinct()
            .CountAsync();
    }

    /// <summary>
    /// Get event type counts for analytics
    /// </summary>
    public async Task<Dictionary<string, int>> GetEventTypeCountsAsync(
        DateTime startDate,
        DateTime endDate)
    {
        return await _context.UserJourneyEvents
            .Where(e => e.Timestamp >= startDate && e.Timestamp <= endDate)
            .GroupBy(e => e.EventType)
            .Select(g => new { EventType = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.EventType, x => x.Count);
    }
}
