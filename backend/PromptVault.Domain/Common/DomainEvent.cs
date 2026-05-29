namespace PromptVault.Domain.Common;

/// <summary>
/// Base class for all domain events.
/// Domain events represent something significant that happened in the domain.
/// They are used for loose coupling and eventual consistency between aggregates.
/// </summary>
public abstract record DomainEvent
{
    /// <summary>
    /// Gets the unique identifier for this event.
    /// </summary>
    public Guid EventId { get; init; } = Guid.NewGuid();

    /// <summary>
    /// Gets when this event occurred (UTC).
    /// </summary>
    public DateTime OccurredAt { get; init; } = DateTime.UtcNow;

    /// <summary>
    /// Protected constructor for derived classes.
    /// </summary>
    protected DomainEvent()
    {
    }
}
