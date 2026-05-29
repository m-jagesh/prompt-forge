using Microsoft.EntityFrameworkCore;
using PromptVault.Application.Interfaces;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Infrastructure.Services;

/// <summary>
/// Service for fetching user avatar URLs from the database
/// FEATURE_026: Avatar display in API responses
/// AUTH_MIGRATION Phase 2: Updated to use Auth0Users table instead of UserManager
/// </summary>
public class UserAvatarService : IUserAvatarService
{
    private readonly PromptVaultDbContext _context;

    public UserAvatarService(PromptVaultDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    /// <summary>
    /// Get avatar URL for a single user
    /// </summary>
    public async Task<string?> GetAvatarUrlAsync(string userId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(userId))
            return null;

        var user = await _context.Auth0Users
            .AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => new { u.AvatarUrl })
            .FirstOrDefaultAsync(cancellationToken);

        return user?.AvatarUrl;
    }

    /// <summary>
    /// Get avatar URLs for multiple users (batch operation)
    /// </summary>
    public async Task<Dictionary<string, string?>> GetAvatarUrlsAsync(
        IEnumerable<string> userIds,
        CancellationToken cancellationToken = default)
    {
        var distinctUserIds = userIds
            .Where(id => !string.IsNullOrEmpty(id))
            .Distinct()
            .ToList();

        if (!distinctUserIds.Any())
            return new Dictionary<string, string?>();

        var users = await _context.Auth0Users
            .AsNoTracking()
            .Where(u => distinctUserIds.Contains(u.Id))
            .Select(u => new { u.Id, u.AvatarUrl })
            .ToListAsync(cancellationToken);

        return users.ToDictionary(u => u.Id, u => u.AvatarUrl);
    }
}
