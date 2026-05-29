using PromptVault.Domain.Common;
using PromptVault.Domain.ValueObjects;

namespace PromptVault.Domain.Aggregates.Bookmarks;

/// <summary>
/// Domain event: Bookmark was added
/// </summary>
public sealed record BookmarkAddedEvent(
    BookmarkId BookmarkId,
    PromptId PromptId,
    string UserId) : DomainEvent;

/// <summary>
/// Domain event: Bookmark was removed
/// </summary>
public sealed record BookmarkRemovedEvent(
    BookmarkId BookmarkId,
    PromptId PromptId,
    string UserId) : DomainEvent;
