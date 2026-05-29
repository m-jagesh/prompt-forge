using Microsoft.EntityFrameworkCore;
using PromptVault.Domain.Aggregates.Moderation;
using PromptVault.Domain.ValueObjects;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Infrastructure.Repositories;

/// <summary>
/// EF Core implementation of IModerationFlagRepository
/// </summary>
public class ModerationFlagRepository : IModerationFlagRepository
{
    private readonly PromptVaultDbContext _context;

    public ModerationFlagRepository(PromptVaultDbContext context)
    {
        _context = context;
    }

    public async Task<ModerationFlag?> GetByIdAsync(ModerationFlagId id, CancellationToken ct = default)
    {
        return await _context.ModerationFlags
            .FirstOrDefaultAsync(f => f.Id == id, ct);
    }

    public async Task<ModerationFlag?> GetByIdNoTrackingAsync(ModerationFlagId id, CancellationToken ct = default)
    {
        return await _context.ModerationFlags
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.Id == id, ct);
    }

    public async Task<IReadOnlyList<ModerationFlag>> GetByTargetAsync(FlagTargetType targetType, Guid targetId, CancellationToken ct = default)
    {
        return await _context.ModerationFlags
            .Where(f => f.TargetType == targetType && f.TargetId == targetId)
            .OrderByDescending(f => f.CreatedAt)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<ModerationFlag>> GetPendingFlagsAsync(int skip = 0, int take = 50, CancellationToken ct = default)
    {
        return await _context.ModerationFlags
            .Where(f => f.Status == FlagStatus.Pending || f.Status == FlagStatus.UnderReview)
            .OrderBy(f => f.CreatedAt) // Oldest first for FIFO processing
            .Skip(skip)
            .Take(take)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<ModerationFlag>> GetByStatusAsync(FlagStatus status, int skip = 0, int take = 50, CancellationToken ct = default)
    {
        return await _context.ModerationFlags
            .Where(f => f.Status == status)
            .OrderByDescending(f => f.CreatedAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<ModerationFlag>> GetByReporterAsync(string userId, CancellationToken ct = default)
    {
        return await _context.ModerationFlags
            .Where(f => f.ReportedByUserId == userId)
            .OrderByDescending(f => f.CreatedAt)
            .ToListAsync(ct);
    }

    public async Task<bool> HasUserFlaggedAsync(FlagTargetType targetType, Guid targetId, string userId, CancellationToken ct = default)
    {
        return await _context.ModerationFlags
            .AnyAsync(f => f.TargetType == targetType && f.TargetId == targetId && f.ReportedByUserId == userId, ct);
    }

    public async Task<int> GetFlagCountAsync(FlagTargetType targetType, Guid targetId, CancellationToken ct = default)
    {
        return await _context.ModerationFlags
            .CountAsync(f => f.TargetType == targetType && f.TargetId == targetId, ct);
    }

    public async Task<int> GetPendingCountAsync(CancellationToken ct = default)
    {
        return await _context.ModerationFlags
            .CountAsync(f => f.Status == FlagStatus.Pending || f.Status == FlagStatus.UnderReview, ct);
    }

    public async Task<bool> ExistsAsync(ModerationFlagId id, CancellationToken ct = default)
    {
        return await _context.ModerationFlags.AnyAsync(f => f.Id == id, ct);
    }

    public async Task AddAsync(ModerationFlag entity, CancellationToken ct = default)
    {
        await _context.ModerationFlags.AddAsync(entity, ct);
    }

    public void Update(ModerationFlag entity)
    {
        _context.ModerationFlags.Update(entity);
    }

    public void Delete(ModerationFlag entity)
    {
        _context.ModerationFlags.Remove(entity);
    }
}
