using PromptVault.Domain.Common;
using PromptVault.Domain.ValueObjects;

namespace PromptVault.Domain.Aggregates.Moderation;

/// <summary>
/// Domain event: Moderation flag was created
/// </summary>
public sealed record FlagCreatedEvent(
    ModerationFlagId FlagId,
    FlagTargetType TargetType,
    Guid TargetId,
    string ReportedByUserId,
    FlagReason Reason) : DomainEvent;

/// <summary>
/// Domain event: Flag was reviewed and actioned
/// </summary>
public sealed record FlagReviewedEvent(
    ModerationFlagId FlagId,
    FlagTargetType TargetType,
    Guid TargetId,
    string ReviewedByUserId,
    FlagStatus NewStatus,
    string? ResolutionNotes) : DomainEvent;

/// <summary>
/// Domain event: Flag was dismissed
/// </summary>
public sealed record FlagDismissedEvent(
    ModerationFlagId FlagId,
    FlagTargetType TargetType,
    Guid TargetId,
    string ReviewedByUserId,
    string? Reason) : DomainEvent;
