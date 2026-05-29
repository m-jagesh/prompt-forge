namespace PromptVault.Domain.Common;

/// <summary>
/// Marker interface for aggregate roots (used by infrastructure for cross-cutting concerns).
/// </summary>
public interface IAggregateRoot
{
    DateTime CreatedAt { get; }
    DateTime? UpdatedAt { get; }
    IReadOnlyCollection<DomainEvent> DomainEvents { get; }
    void ClearDomainEvents();
}

/// <summary>
/// Base class for all aggregate roots in the domain.
/// Aggregate roots are the entry points for all operations on an aggregate.
/// They maintain consistency boundaries and raise domain events.
/// </summary>
/// <typeparam name="TId">The type of the aggregate root identifier</typeparam>
public abstract class AggregateRoot<TId> : Entity<TId>, IAggregateRoot
    where TId : notnull
{
    private readonly List<DomainEvent> _domainEvents = new();

    /// <summary>
    /// Gets the collection of domain events that have been raised by this aggregate.
    /// </summary>
    public IReadOnlyCollection<DomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    /// <summary>
    /// Gets or sets when this aggregate was created (UTC).
    /// </summary>
    public DateTime CreatedAt { get; protected set; }

    /// <summary>
    /// Gets or sets when this aggregate was last updated (UTC).
    /// Null if never updated.
    /// </summary>
    public DateTime? UpdatedAt { get; protected set; }

    /// <summary>
    /// Protected constructor for aggregate roots.
    /// </summary>
    protected AggregateRoot()
    {
    }

    /// <summary>
    /// Constructor with ID for derived classes.
    /// </summary>
    protected AggregateRoot(TId id) : base(id)
    {
    }

    /// <summary>
    /// Adds a domain event to be published when the aggregate is persisted.
    /// </summary>
    /// <param name="domainEvent">The domain event to add</param>
    protected void AddDomainEvent(DomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }

    /// <summary>
    /// Clears all domain events. Called by infrastructure after events are published.
    /// </summary>
    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }

    /// <summary>
    /// Sets the UpdatedAt timestamp to current UTC time.
    /// Call this in domain methods that modify the aggregate.
    /// </summary>
    protected void MarkAsUpdated()
    {
        UpdatedAt = DateTime.UtcNow;
    }
}
