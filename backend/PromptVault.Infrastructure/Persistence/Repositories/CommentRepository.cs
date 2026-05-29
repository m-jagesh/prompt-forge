using Microsoft.EntityFrameworkCore;
using PromptVault.Domain.Aggregates.Comments;
using PromptVault.Domain.Repositories;
using PromptVault.Domain.ValueObjects;

namespace PromptVault.Infrastructure.Persistence.Repositories;

/// <summary>
/// Repository implementation for Comment aggregate
/// </summary>
public sealed class CommentRepository : ICommentRepository
{
    private readonly PromptVaultDbContext _context;

    public CommentRepository(PromptVaultDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    /// <summary>
    /// Get a comment by its ID
    /// </summary>
    public async Task<Comment?> GetByIdAsync(CommentId id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<Comment>()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    /// <summary>
    /// Get a comment by ID without tracking (read-only)
    /// </summary>
    public async Task<Comment?> GetByIdNoTrackingAsync(CommentId id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<Comment>()
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    /// <summary>
    /// Get all comments for a prompt with optional filtering
    /// </summary>
    public async Task<IReadOnlyList<Comment>> GetByPromptIdAsync(
        PromptId promptId,
        bool includeHidden = false,
        bool includeDeleted = false,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Set<Comment>()
            .AsNoTracking()
            .Where(c => c.PromptId == promptId);

        // Apply visibility filters
        if (!includeHidden)
        {
            query = query.Where(c => !c.IsHidden);
        }

        if (!includeDeleted)
        {
            query = query.Where(c => !c.IsDeleted);
        }

        return await query
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Get count of comments for a prompt with optional filtering
    /// </summary>
    public async Task<int> GetCommentCountAsync(
        PromptId promptId,
        bool includeHidden = false,
        bool includeDeleted = false,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Set<Comment>()
            .Where(c => c.PromptId == promptId);

        // Apply visibility filters
        if (!includeHidden)
        {
            query = query.Where(c => !c.IsHidden);
        }

        if (!includeDeleted)
        {
            query = query.Where(c => !c.IsDeleted);
        }

        return await query.CountAsync(cancellationToken);
    }

    /// <summary>
    /// Get comment counts for multiple prompts in a single query (batch operation to avoid N+1)
    /// </summary>
    public async Task<Dictionary<PromptId, int>> GetCommentCountsByPromptIdsAsync(
        IEnumerable<PromptId> promptIds,
        bool includeHidden = false,
        bool includeDeleted = false,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Set<Comment>()
            .Where(c => promptIds.Contains(c.PromptId));

        // Apply visibility filters
        if (!includeHidden)
        {
            query = query.Where(c => !c.IsHidden);
        }

        if (!includeDeleted)
        {
            query = query.Where(c => !c.IsDeleted);
        }

        // Group by PromptId and count
        var counts = await query
            .GroupBy(c => c.PromptId)
            .Select(g => new { PromptId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.PromptId, x => x.Count, cancellationToken);

        return counts;
    }

    /// <summary>
    /// Add a new comment
    /// </summary>
    public async Task AddAsync(Comment comment, CancellationToken cancellationToken = default)
    {
        await _context.Set<Comment>().AddAsync(comment, cancellationToken);
    }

    /// <summary>
    /// Update an existing comment
    /// </summary>
    public void Update(Comment comment)
    {
        _context.Set<Comment>().Update(comment);
    }

    /// <summary>
    /// Delete a comment (hard delete - use Comment.Delete() for soft delete)
    /// </summary>
    public void Delete(Comment comment)
    {
        _context.Set<Comment>().Remove(comment);
    }

    /// <summary>
    /// Check if a comment exists by ID
    /// </summary>
    public async Task<bool> ExistsAsync(CommentId id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<Comment>()
            .AnyAsync(c => c.Id == id, cancellationToken);
    }
}
