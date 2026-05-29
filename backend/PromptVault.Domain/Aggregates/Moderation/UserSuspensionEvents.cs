using PromptVault.Domain.Common;
using PromptVault.Domain.ValueObjects;

namespace PromptVault.Domain.Aggregates.Moderation;

/// <summary>
/// Domain event: User was suspended
/// </summary>
public sealed record UserSuspendedEvent(
    SuspensionId SuspensionId,
    string UserId,
    string SuspendedByUserId,
    string Reason,
    DateTime? ExpiresAt,
    bool IsPermanent) : DomainEvent;

/// <summary>
/// Domain event: User suspension was manually lifted
/// </summary>
public sealed record UserUnsuspendedEvent(
    SuspensionId SuspensionId,
    string UserId,
    string UnsuspendedByUserId) : DomainEvent;

/// <summary>
/// Domain event: User suspension expired naturally
/// </summary>
public sealed record SuspensionExpiredEvent(
    SuspensionId SuspensionId,
    string UserId,
    DateTime ExpiredAt) : DomainEvent;
