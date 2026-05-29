namespace PromptVault.Domain.Common;

/// <summary>
/// Base class for all entities in the domain.
/// Entities have a unique identifier and lifecycle.
/// Equality is based on ID, not properties.
/// </summary>
/// <typeparam name="TId">The type of the entity identifier (e.g., PromptId, CommentId)</typeparam>
public abstract class Entity<TId> : IEquatable<Entity<TId>>
    where TId : notnull
{
    /// <summary>
    /// Gets the unique identifier for this entity.
    /// </summary>
    public TId Id { get; internal set; } = default!;

    /// <summary>
    /// Protected constructor to enforce use of factory methods or derived class constructors.
    /// </summary>
    protected Entity()
    {
    }

    /// <summary>
    /// Constructor with ID for derived classes.
    /// </summary>
    /// <param name="id">The unique identifier</param>
    protected Entity(TId id)
    {
        Id = id;
    }

    /// <summary>
    /// Determines whether two entities are equal based on their ID.
    /// </summary>
    public bool Equals(Entity<TId>? other)
    {
        if (other is null)
            return false;

        if (ReferenceEquals(this, other))
            return true;

        if (GetType() != other.GetType())
            return false;

        return EqualityComparer<TId>.Default.Equals(Id, other.Id);
    }

    /// <summary>
    /// Determines whether the specified object is equal to the current entity.
    /// </summary>
    public override bool Equals(object? obj)
    {
        return obj is Entity<TId> entity && Equals(entity);
    }

    /// <summary>
    /// Serves as the default hash function based on entity ID.
    /// </summary>
    public override int GetHashCode()
    {
        return EqualityComparer<TId>.Default.GetHashCode(Id);
    }

    /// <summary>
    /// Equality operator.
    /// </summary>
    public static bool operator ==(Entity<TId>? left, Entity<TId>? right)
    {
        return Equals(left, right);
    }

    /// <summary>
    /// Inequality operator.
    /// </summary>
    public static bool operator !=(Entity<TId>? left, Entity<TId>? right)
    {
        return !Equals(left, right);
    }
}
