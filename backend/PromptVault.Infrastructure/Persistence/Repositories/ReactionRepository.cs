using Microsoft.EntityFrameworkCore;
using PromptVault.Domain.Aggregates.Comments;
using PromptVault.Domain.Repositories;
using PromptVault.Domain.ValueObjects;

namespace PromptVault.Infrastructure.Persistence.Repositories;

/// <summary>
/// Repository implementation for Reaction entity.
/// Handles persistence of comment reactions.
/// </summary>
public sealed class ReactionRepository : IReactionRepository
{
    private readonly PromptVaultDbContext _context;

    public ReactionRepository(PromptVaultDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    /// <summary>
    /// Adds a reaction to the repository.
    /// </summary>
    public async Task AddAsync(Reaction reaction, CancellationToken cancellationToken = default)
    {
        if (reaction == null)
            throw new ArgumentNullException(nameof(reaction));

        await _context.Set<Reaction>().AddAsync(reaction, cancellationToken);
    }

    /// <summary>
    /// Removes a reaction from the repository.
    /// </summary>
    public Task RemoveAsync(Reaction reaction, CancellationToken cancellationToken = default)
    {
        if (reaction == null)
            throw new ArgumentNullException(nameof(reaction));

        _context.Set<Reaction>().Remove(reaction);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Gets all reactions for a specific comment.
    /// </summary>
    public async Task<IReadOnlyList<Reaction>> GetByCommentIdAsync(
        CommentId commentId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<Reaction>()
            .AsNoTracking()
            .Where(r => r.CommentId == commentId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Gets a user's reaction to a specific comment.
    /// </summary>
    public async Task<Reaction?> GetUserReactionAsync(
        CommentId commentId,
        string userId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<Reaction>()
            .Where(r => r.CommentId == commentId && r.ReactorUserId == userId)
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <summary>
    /// Gets reaction counts grouped by type for a comment.
    /// This method queries the database for accurate counts.
    /// Note: For performance, consider using denormalized counts on Comment aggregate.
    /// </summary>
    public async Task<Dictionary<ReactionType, int>> GetReactionCountsAsync(
        CommentId commentId,
        CancellationToken cancellationToken = default)
    {
        var reactionCounts = await _context.Set<Reaction>()
            .AsNoTracking()
            .Where(r => r.CommentId == commentId)
            .GroupBy(r => r.ReactionType)
            .Select(g => new { ReactionType = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        // Initialize all reaction types with 0
        var result = new Dictionary<ReactionType, int>
        {
            { ReactionType.Like, 0 },
            { ReactionType.Helpful, 0 },
            { ReactionType.Insightful, 0 },
            { ReactionType.Funny, 0 },
            { ReactionType.Celebrate, 0 }
        };

        // Update with actual counts
        foreach (var item in reactionCounts)
        {
            result[item.ReactionType] = item.Count;
        }

        return result;
    }
}
