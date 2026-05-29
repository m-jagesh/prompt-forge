using Microsoft.EntityFrameworkCore;
using PromptVault.Domain.Aggregates.Ratings;
using PromptVault.Domain.ValueObjects;
using PromptVault.Infrastructure.Persistence;
using RatingAggregate = PromptVault.Domain.Aggregates.Ratings.Rating;

namespace PromptVault.Infrastructure.Repositories;

/// <summary>
/// EF Core implementation of IRatingRepository
/// </summary>
public class RatingRepository : IRatingRepository
{
    private readonly PromptVaultDbContext _context;

    public RatingRepository(PromptVaultDbContext context)
    {
        _context = context;
    }

    public async Task<RatingAggregate?> GetByIdAsync(RatingId id, CancellationToken ct = default)
    {
        return await _context.Ratings
            .FirstOrDefaultAsync(r => r.Id == id, ct);
    }

    public async Task<RatingAggregate?> GetByIdNoTrackingAsync(RatingId id, CancellationToken ct = default)
    {
        return await _context.Ratings
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id, ct);
    }

    public async Task<RatingAggregate?> GetByPromptAndUserAsync(PromptId promptId, string userId, CancellationToken ct = default)
    {
        // Query by PromptId and UserId since the unique constraint is on these fields
        var query = _context.Ratings
            .Where(r => r.PromptId == promptId && r.UserId == userId);

        return await query.FirstOrDefaultAsync(ct);
    }

    public async Task<IReadOnlyList<RatingAggregate>> GetByPromptIdAsync(PromptId promptId, CancellationToken ct = default)
    {
        return await _context.Ratings
            .Where(r => r.PromptId == promptId)
            .ToListAsync(ct);
    }

    public async Task<(int Count, decimal Average)> GetStatisticsAsync(PromptId promptId, CancellationToken ct = default)
    {
        var ratings = await _context.Ratings
            .Where(r => r.PromptId == promptId)
            .Select(r => r.RatingValue)
            .ToListAsync(ct);

        if (ratings.Count == 0)
            return (0, 0m);

        var average = (decimal)ratings.Average();
        return (ratings.Count, Math.Round(average, 2));
    }

    public async Task<bool> HasRatedAsync(PromptId promptId, string userId, CancellationToken ct = default)
    {
        return await _context.Ratings
            .Where(r => r.PromptId == promptId && r.UserId == userId)
            .AnyAsync(ct);
    }

    public async Task<bool> ExistsAsync(RatingId id, CancellationToken ct = default)
    {
        return await _context.Ratings.AnyAsync(r => r.Id == id, ct);
    }

    public async Task AddAsync(RatingAggregate entity, CancellationToken ct = default)
    {
        await _context.Ratings.AddAsync(entity, ct);
    }

    public void Update(RatingAggregate entity)
    {
        _context.Ratings.Update(entity);
    }

    public void Delete(RatingAggregate entity)
    {
        _context.Ratings.Remove(entity);
    }
}
