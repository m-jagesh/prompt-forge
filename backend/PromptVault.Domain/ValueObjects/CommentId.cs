using PromptVault.Domain.Common;

namespace PromptVault.Domain.ValueObjects;

/// <summary>
/// Strongly-typed identifier for Comment aggregates.
/// Provides type safety and prevents mixing of different entity IDs.
/// </summary>
public sealed class CommentId : ValueObject
{
    /// <summary>
    /// Gets the underlying Guid value.
    /// </summary>
    public Guid Value { get; }

    /// <summary>
    /// Gets an empty CommentId.
    /// </summary>
    public static CommentId Empty => new(Guid.Empty);

    /// <summary>
    /// Private constructor to enforce use of factory methods.
    /// </summary>
    private CommentId(Guid value)
    {
        Value = value;
    }

    /// <summary>
    /// Creates a new CommentId with a new Guid.
    /// </summary>
    public static CommentId NewId() => new(Guid.NewGuid());

    /// <summary>
    /// Creates a CommentId from an existing Guid.
    /// </summary>
    /// <param name="value">The Guid value</param>
    public static CommentId Create(Guid value) => new(value);

    /// <summary>
    /// Implicit conversion from CommentId to Guid.
    /// </summary>
    public static implicit operator Guid(CommentId commentId) => commentId.Value;

    /// <summary>
    /// Explicit conversion from Guid to CommentId.
    /// </summary>
    public static explicit operator CommentId(Guid value) => new(value);

    /// <summary>
    /// Returns the string representation of the CommentId.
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
