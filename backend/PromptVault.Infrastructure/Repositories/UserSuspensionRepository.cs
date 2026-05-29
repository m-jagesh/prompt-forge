using Microsoft.EntityFrameworkCore;
using PromptVault.Domain.Aggregates.Moderation;
using PromptVault.Domain.ValueObjects;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Infrastructure.Repositories;

/// <summary>
/// EF Core implementation of IUserSuspensionRepository
/// </summary>
public class UserSuspensionRepository : IUserSuspensionRepository
{
    private readonly PromptVaultDbContext _context;

    public UserSuspensionRepository(PromptVaultDbContext context)
    {
        _context = context;
    }

    public async Task<UserSuspension?> GetByIdAsync(SuspensionId id, CancellationToken ct = default)
    {
        return await _context.UserSuspensions
            .FirstOrDefaultAsync(s => s.Id == id, ct);
    }

    public async Task<UserSuspension?> GetByIdNoTrackingAsync(SuspensionId id, CancellationToken ct = default)
    {
        return await _context.UserSuspensions
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id, ct);
    }

    public async Task<UserSuspension?> GetActiveByUserIdAsync(string userId, CancellationToken ct = default)
    {
        return await _context.UserSuspensions
            .Where(s => s.UserId == userId && s.IsActive)
            .OrderByDescending(s => s.SuspendedAt)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<IReadOnlyList<UserSuspension>> GetByUserIdAsync(string userId, CancellationToken ct = default)
    {
        return await _context.UserSuspensions
            .Where(s => s.UserId == userId)
            .OrderByDescending(s => s.SuspendedAt)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<UserSuspension>> GetActiveSuspensionsAsync(CancellationToken ct = default)
    {
        return await _context.UserSuspensions
            .Where(s => s.IsActive)
            .OrderByDescending(s => s.SuspendedAt)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<UserSuspension>> GetExpiredSuspensionsAsync(CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        return await _context.UserSuspensions
            .Where(s => s.IsActive && s.ExpiresAt != null && s.ExpiresAt <= now)
            .ToListAsync(ct);
    }

    public async Task<bool> IsUserSuspendedAsync(string userId, CancellationToken ct = default)
    {
        return await _context.UserSuspensions
            .AnyAsync(s => s.UserId == userId && s.IsActive, ct);
    }

    public async Task<int> GetSuspensionCountAsync(string userId, CancellationToken ct = default)
    {
        return await _context.UserSuspensions
            .CountAsync(s => s.UserId == userId, ct);
    }

    public async Task<bool> ExistsAsync(SuspensionId id, CancellationToken ct = default)
    {
        return await _context.UserSuspensions.AnyAsync(s => s.Id == id, ct);
    }

    public async Task AddAsync(UserSuspension entity, CancellationToken ct = default)
    {
        await _context.UserSuspensions.AddAsync(entity, ct);
    }

    public void Update(UserSuspension entity)
    {
        _context.UserSuspensions.Update(entity);
    }

    public void Delete(UserSuspension entity)
    {
        _context.UserSuspensions.Remove(entity);
    }
}
