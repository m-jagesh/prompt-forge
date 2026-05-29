using Microsoft.EntityFrameworkCore;
using PromptVault.Domain.Aggregates.Prompts;
using PromptVault.Domain.Repositories;
using PromptVault.Domain.ValueObjects;

namespace PromptVault.Infrastructure.Persistence.Repositories;

/// <summary>
/// Repository implementation for Prompt aggregate.
/// Provides data access operations for the Prompt domain aggregate.
/// </summary>
public sealed class PromptRepository : IPromptRepository
{
    private readonly PromptVaultDbContext _context;

    public PromptRepository(PromptVaultDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<Prompt?> GetByIdAsync(PromptId id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<Prompt>()
            // TODO Phase 4: Add .Include(p => p.Versions) when PromptVersion aggregate is implemented
            // TODO Phase 4: Add .Include(p => p.Views) when PromptView aggregate is implemented
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<Prompt?> GetByIdNoTrackingAsync(PromptId id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<Prompt>()
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Prompt>> GetAllAsync(
        int skip,
        int take,
        PromptSortBy sortBy = PromptSortBy.Newest,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Set<Prompt>().AsNoTracking();

        query = ApplySorting(query, sortBy);

        return await query
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Prompt>> GetByOwnerUserIdAsync(
        string userId,
        int skip,
        int take,
        PromptSortBy sortBy = PromptSortBy.Newest,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return Array.Empty<Prompt>();

        if (skip < 0) skip = 0;
        if (take < 1) take = 10;
        if (take > 1000) take = 1000; // Reasonable upper limit

        var query = _context.Set<Prompt>()
            .AsNoTracking()
            .Where(p => p.Ownership.OwnerUserId == userId);

        query = ApplySorting(query, sortBy);

        return await query
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetCountByOwnerUserIdAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return 0;

        return await _context.Set<Prompt>()
            .AsNoTracking()
            .Where(p => p.Ownership.OwnerUserId == userId)
            .CountAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Prompt>> SearchAsync(
        string searchTerm,
        int skip,
        int take,
        PromptSortBy sortBy = PromptSortBy.Relevance,
        CancellationToken cancellationToken = default)
    {
        // PERF-003: For SQLite (dev), use in-memory filtering due to EF Core translation issues with Value Objects
        // For PostgreSQL (prod), use optimized database-level filtering
        var isSqlite = _context.Database.IsSqlite();

        if (isSqlite)
        {
            // SQLite: Load data and filter in memory (acceptable for dev/demo with smaller datasets)
            // This avoids EF Core translation issues with Value Objects in SQLite
            var allPrompts = await _context.Set<Prompt>()
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            // Filter in memory (case-insensitive)
            var searchLower = searchTerm.ToLower();
            var filtered = allPrompts
                .Where(p =>
                    !p.ModerationInfo.IsHidden && // Exclude hidden prompts
                    (p.Title.Value.ToLower().Contains(searchLower) ||
                    p.PromptText.Value.ToLower().Contains(searchLower) ||
                    (p.Description?.Value?.ToLower().Contains(searchLower) ?? false)))
                .ToList();

            // Sort in memory
            var sorted = ApplySortingInMemory(filtered, sortBy);

            return sorted
                .Skip(skip)
                .Take(take)
                .ToList();
        }
        else
        {
            // PostgreSQL: Use optimized database-level filtering
            var query = _context.Set<Prompt>()
                .AsNoTracking()
                .Where(p =>
                    !p.ModerationInfo.IsHidden && // Exclude hidden prompts
                    (p.Title.Value.Contains(searchTerm) ||
                    p.PromptText.Value.Contains(searchTerm) ||
                    (p.Description != null && p.Description.Value != null &&
                     p.Description.Value.Contains(searchTerm))));

            query = ApplySorting(query, sortBy);

            return await query
                .Skip(skip)
                .Take(take)
                .ToListAsync(cancellationToken);
        }
    }

    public async Task<IReadOnlyList<Prompt>> GetByTagsAsync(
        IEnumerable<string> tags,
        int skip,
        int take,
        PromptSortBy sortBy = PromptSortBy.Newest,
        CancellationToken cancellationToken = default)
    {
        var tagArray = tags.ToArray();

        var query = _context.Set<Prompt>()
            .AsNoTracking()
            .Where(p =>
                !p.ModerationInfo.IsHidden && // Exclude hidden prompts
                p.Metadata.UseCaseTags.Any(tag => tagArray.Contains(tag)));

        query = ApplySorting(query, sortBy);

        return await query
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Prompt prompt, CancellationToken cancellationToken = default)
    {
        await _context.Set<Prompt>().AddAsync(prompt, cancellationToken);
    }

    public void Update(Prompt prompt)
    {
        _context.Set<Prompt>().Update(prompt);
    }

    public void Delete(Prompt prompt)
    {
        _context.Set<Prompt>().Remove(prompt);
    }

    public async Task<bool> ExistsAsync(PromptId id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<Prompt>()
            .AnyAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<int> GetCountAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<Prompt>()
            .CountAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Prompt>> GetVisiblePromptsAsync(
        int skip,
        int take,
        PromptSortBy sortBy = PromptSortBy.Newest,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Set<Prompt>()
            .AsNoTracking()
            .Where(p => !p.ModerationInfo.IsHidden);

        query = ApplySorting(query, sortBy);

        return await query
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetVisibleCountAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<Prompt>()
            .CountAsync(p => !p.ModerationInfo.IsHidden, cancellationToken);
    }

    public async Task<bool> HasViewedAsync(PromptId promptId, Guid sessionId, CancellationToken cancellationToken = default)
    {
        return await _context.PromptViews
            .AnyAsync(pv => pv.PromptId == promptId.Value && pv.SessionId == sessionId, cancellationToken);
    }

    /// <summary>
    /// Apply sorting to an IQueryable<Prompt> (for database-level sorting).
    /// PERF-003: All sorting done at database level for optimal performance.
    /// </summary>
    private IQueryable<Prompt> ApplySorting(IQueryable<Prompt> query, PromptSortBy sortBy)
    {
        return sortBy switch
        {
            PromptSortBy.Newest => query.OrderByDescending(p => p.CreatedAt),
            PromptSortBy.Oldest => query.OrderBy(p => p.CreatedAt),
            PromptSortBy.Relevance => query.OrderByDescending(p => p.CreatedAt), // Fallback to Newest for now
            PromptSortBy.MostRated => query.OrderByDescending(p => p.RatingCount).ThenByDescending(p => p.CreatedAt),
            PromptSortBy.BestRated => query.OrderByDescending(p => p.AverageRating).ThenByDescending(p => p.CreatedAt),
            PromptSortBy.MostViewed => query.OrderByDescending(p => p.ViewCount).ThenByDescending(p => p.CreatedAt),
            PromptSortBy.MostCopied => query.OrderByDescending(p => p.CopyCount).ThenByDescending(p => p.CreatedAt),
            PromptSortBy.MostDiscussed => query.OrderByDescending(p => p.CommentCount).ThenByDescending(p => p.CreatedAt),
            _ => query.OrderByDescending(p => p.CreatedAt)
        };
    }

    /// <summary>
    /// Apply sorting to an in-memory collection (for SQLite dev mode).
    /// Used when database translation fails with Value Objects.
    /// </summary>
    private IEnumerable<Prompt> ApplySortingInMemory(IEnumerable<Prompt> prompts, PromptSortBy sortBy)
    {
        return sortBy switch
        {
            PromptSortBy.Newest => prompts.OrderByDescending(p => p.CreatedAt),
            PromptSortBy.Oldest => prompts.OrderBy(p => p.CreatedAt),
            PromptSortBy.Relevance => prompts.OrderByDescending(p => p.CreatedAt), // Fallback to Newest for now
            PromptSortBy.MostRated => prompts.OrderByDescending(p => p.RatingCount).ThenByDescending(p => p.CreatedAt),
            PromptSortBy.BestRated => prompts.OrderByDescending(p => p.AverageRating).ThenByDescending(p => p.CreatedAt),
            PromptSortBy.MostViewed => prompts.OrderByDescending(p => p.ViewCount).ThenByDescending(p => p.CreatedAt),
            PromptSortBy.MostCopied => prompts.OrderByDescending(p => p.CopyCount).ThenByDescending(p => p.CreatedAt),
            PromptSortBy.MostDiscussed => prompts.OrderByDescending(p => p.CommentCount).ThenByDescending(p => p.CreatedAt),
            _ => prompts.OrderByDescending(p => p.CreatedAt)
        };
    }
}
