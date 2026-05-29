using PromptVault.Domain.Common;

namespace PromptVault.Domain.ValueObjects;

/// <summary>
/// Strongly-typed identifier for Rating entities.
/// Provides type safety and prevents mixing of different entity IDs.
/// </summary>
public sealed class RatingId : ValueObject
{
    /// <summary>
    /// Gets the underlying Guid value.
    /// </summary>
    public Guid Value { get; }

    /// <summary>
    /// Gets an empty RatingId.
    /// </summary>
    public static RatingId Empty => new(Guid.Empty);

    /// <summary>
    /// Private constructor to enforce use of factory methods.
    /// </summary>
    private RatingId(Guid value)
    {
        Value = value;
    }

    /// <summary>
    /// Creates a new RatingId with a new Guid.
    /// </summary>
    public static RatingId NewId() => new(Guid.NewGuid());

    /// <summary>
    /// Creates a RatingId from an existing Guid.
    /// </summary>
    /// <param name="value">The Guid value</param>
    public static RatingId Create(Guid value) => new(value);

    /// <summary>
    /// Implicit conversion from RatingId to Guid.
    /// </summary>
    public static implicit operator Guid(RatingId ratingId) => ratingId.Value;

    /// <summary>
    /// Explicit conversion from Guid to RatingId.
    /// </summary>
    public static explicit operator RatingId(Guid value) => new(value);

    /// <summary>
    /// Returns the string representation of the RatingId.
    /// </summary>
    public override string ToString() => Value.ToString();

    /// <summary>
    /// Gets the equality components for value object comparison.
    /// </summary>
    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}
