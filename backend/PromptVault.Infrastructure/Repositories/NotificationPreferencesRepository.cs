using Microsoft.EntityFrameworkCore;
using PromptVault.Domain.Entities;
using PromptVault.Domain.Repositories;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Infrastructure.Repositories;

/// <summary>
/// Repository for managing user notification preferences with EF Core.
/// </summary>
public class NotificationPreferencesRepository : INotificationPreferencesRepository
{
    private readonly PromptVaultDbContext _context;

    public NotificationPreferencesRepository(PromptVaultDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Gets notification preferences for a specific user.
    /// </summary>
    public async Task<NotificationPreferences?> GetByUserIdAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        return await _context.NotificationPreferences
            .FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);
    }

    /// <summary>
    /// Gets notification preferences for a specific user with no tracking (read-only).
    /// </summary>
    public async Task<NotificationPreferences?> GetByUserIdAsNoTrackingAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        return await _context.NotificationPreferences
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);
    }

    /// <summary>
    /// Adds new notification preferences for a user.
    /// </summary>
    public async Task AddAsync(
        NotificationPreferences preferences,
        CancellationToken cancellationToken = default)
    {
        await _context.NotificationPreferences.AddAsync(preferences, cancellationToken);
    }

    /// <summary>
    /// Updates existing notification preferences.
    /// Handles optimistic concurrency control via Version field.
    /// </summary>
    public void Update(NotificationPreferences preferences)
    {
        // Attach the entity if it's not already tracked
        var entry = _context.Entry(preferences);
        if (entry.State == EntityState.Detached)
        {
            _context.NotificationPreferences.Attach(preferences);
            entry = _context.Entry(preferences);
        }
        
        // Update timestamp
        preferences.UpdatedAt = DateTime.UtcNow;
        
        // Increment version for optimistic locking
        preferences.Version++;
        
        // Mark as modified
        entry.State = EntityState.Modified;
    }

    /// <summary>
    /// Checks if notification preferences exist for a user.
    /// </summary>
    public async Task<bool> ExistsAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        return await _context.NotificationPreferences
            .AsNoTracking()
            .AnyAsync(p => p.UserId == userId, cancellationToken);
    }
}
