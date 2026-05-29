using Microsoft.EntityFrameworkCore;
using PromptVault.Domain.Aggregates.Bookmarks;
using PromptVault.Domain.ValueObjects;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Infrastructure.Repositories;

/// <summary>
/// EF Core implementation of IBookmarkRepository
/// </summary>
public class BookmarkRepository : IBookmarkRepository
{
    private readonly PromptVaultDbContext _context;

    public BookmarkRepository(PromptVaultDbContext context)
    {
        _context = context;
    }

    public async Task<Bookmark?> GetByIdAsync(BookmarkId id, CancellationToken ct = default)
    {
        return await _context.Bookmarks
            .FirstOrDefaultAsync(b => b.Id == id, ct);
    }

    public async Task<Bookmark?> GetByIdNoTrackingAsync(BookmarkId id, CancellationToken ct = default)
    {
        return await _context.Bookmarks
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id, ct);
    }

    public async Task<Bookmark?> GetByUserAndPromptAsync(string userId, PromptId promptId, CancellationToken ct = default)
    {
        return await _context.Bookmarks
            .FirstOrDefaultAsync(b => b.UserId == userId && b.PromptId == promptId, ct);
    }

    public async Task<IReadOnlyList<Bookmark>> GetByUserIdAsync(string userId, int skip = 0, int take = 50, CancellationToken ct = default)
    {
        return await _context.Bookmarks
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.CreatedAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Bookmark>> GetByPromptIdAsync(PromptId promptId, CancellationToken ct = default)
    {
        return await _context.Bookmarks
            .Where(b => b.PromptId == promptId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync(ct);
    }

    public async Task<bool> ExistsAsync(string userId, PromptId promptId, CancellationToken ct = default)
    {
        return await _context.Bookmarks
            .AnyAsync(b => b.UserId == userId && b.PromptId == promptId, ct);
    }

    public async Task<bool> ExistsAsync(BookmarkId id, CancellationToken ct = default)
    {
        return await _context.Bookmarks.AnyAsync(b => b.Id == id, ct);
    }

    public async Task<int> GetCountByUserAsync(string userId, CancellationToken ct = default)
    {
        return await _context.Bookmarks
            .CountAsync(b => b.UserId == userId, ct);
    }

    public async Task<int> GetCountByPromptAsync(PromptId promptId, CancellationToken ct = default)
    {
        return await _context.Bookmarks
            .CountAsync(b => b.PromptId == promptId, ct);
    }

    public async Task AddAsync(Bookmark entity, CancellationToken ct = default)
    {
        await _context.Bookmarks.AddAsync(entity, ct);
        await _context.SaveChangesAsync(ct);
    }

    public void Update(Bookmark entity)
    {
        _context.Bookmarks.Update(entity);
    }

    public void Delete(Bookmark entity)
    {
        _context.Bookmarks.Remove(entity);
    }

    public async Task SaveChangesAsync(CancellationToken ct = default)
    {
        await _context.SaveChangesAsync(ct);
    }
}
