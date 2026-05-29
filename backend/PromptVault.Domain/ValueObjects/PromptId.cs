using PromptVault.Domain.Common;

namespace PromptVault.Domain.ValueObjects;

/// <summary>
/// Strongly-typed identifier for Prompt aggregates.
/// Provides type safety and prevents mixing of different entity IDs.
/// </summary>
public sealed class PromptId : ValueObject
{
    /// <summary>
    /// Gets the underlying Guid value.
    /// </summary>
    public Guid Value { get; }

    /// <summary>
    /// Gets an empty PromptId.
    /// </summary>
    public static PromptId Empty => new(Guid.Empty);

    /// <summary>
    /// Private constructor to enforce use of factory methods.
    /// </summary>
    private PromptId(Guid value)
    {
        Value = value;
    }

    /// <summary>
    /// Creates a new PromptId with a new Guid.
    /// </summary>
    public static PromptId NewId() => new(Guid.NewGuid());

    /// <summary>
    /// Creates a PromptId from an existing Guid.
    /// </summary>
    /// <param name="value">The Guid value</param>
    public static PromptId Create(Guid value) => new(value);

    /// <summary>
    /// Implicit conversion from PromptId to Guid.
    /// </summary>
    public static implicit operator Guid(PromptId promptId) => promptId.Value;

    /// <summary>
    /// Explicit conversion from Guid to PromptId.
    /// </summary>
    public static explicit operator PromptId(Guid value) => new(value);

    /// <summary>
    /// Returns the string representation of the PromptId.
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
