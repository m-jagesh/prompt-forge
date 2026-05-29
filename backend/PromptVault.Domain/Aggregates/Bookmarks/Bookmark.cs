using PromptVault.Domain.Common;
using PromptVault.Domain.ValueObjects;

namespace PromptVault.Domain.Aggregates.Bookmarks;

/// <summary>
/// Bookmark aggregate root - represents a user's saved/bookmarked prompt.
/// Business rules: One bookmark per user per prompt, only authenticated users can bookmark.
/// Phase 3: DDD Migration - Converting from anemic Data.Entities.Bookmark
/// </summary>
public sealed class Bookmark : AggregateRoot<BookmarkId>
{
    /// <summary>
    /// ID of the bookmarked prompt
    /// </summary>
    public PromptId PromptId { get; private set; } = null!;

    /// <summary>
    /// ID of the user who bookmarked the prompt
    /// </summary>
    public string UserId { get; private set; } = null!;

    /// <summary>
    /// Optional notes about why this prompt was bookmarked
    /// </summary>
    public string? Notes { get; private set; }

    /// <summary>
    /// EF Core constructor
    /// </summary>
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor.
    private Bookmark() { }
#pragma warning restore CS8618

    /// <summary>
    /// Private constructor for domain logic
    /// </summary>
    private Bookmark(
        BookmarkId id,
        PromptId promptId,
        string userId,
        string? notes = null)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentException("User ID cannot be empty", nameof(userId));

        Id = id;
        PromptId = promptId;
        UserId = userId;
        Notes = notes;
        // CreatedAt is automatically set by AuditInterceptor
    }

    /// <summary>
    /// Factory method: Add a bookmark
    /// </summary>
    public static Bookmark Add(PromptId promptId, string userId, string? notes = null)
    {
        var bookmark = new Bookmark(
            BookmarkId.Create(Guid.NewGuid()),
            promptId,
            userId,
            notes);

        bookmark.AddDomainEvent(new BookmarkAddedEvent(
            bookmark.Id,
            bookmark.PromptId,
            bookmark.UserId));

        return bookmark;
    }

    /// <summary>
    /// Update bookmark notes
    /// </summary>
    public void UpdateNotes(string? notes)
    {
        Notes = notes;
    }

    /// <summary>
    /// Check if this bookmark belongs to the given user
    /// </summary>
    public bool BelongsTo(string userId) => UserId == userId;
}
