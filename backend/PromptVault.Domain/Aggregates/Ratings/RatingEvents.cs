using PromptVault.Domain.Common;
using PromptVault.Domain.ValueObjects;

namespace PromptVault.Domain.Aggregates.Ratings;

/// <summary>
/// Domain event: Rating was submitted for a prompt
/// </summary>
public sealed record RatingSubmittedEvent(
    RatingId RatingId,
    PromptId PromptId,
    int RatingValue,
    string UserId) : DomainEvent;

/// <summary>
/// Domain event: Rating value was updated
/// </summary>
public sealed record RatingUpdatedEvent(
    RatingId RatingId,
    PromptId PromptId,
    int OldValue,
    int NewValue,
    string UserId) : DomainEvent;

/// <summary>
/// Domain event: Rating was removed
/// </summary>
public sealed record RatingRemovedEvent(
    RatingId RatingId,
    PromptId PromptId,
    int RatingValue,
    string UserId) : DomainEvent;
