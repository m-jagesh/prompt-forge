using PromptVault.Domain.Common;
using PromptVault.Domain.Exceptions;

namespace PromptVault.Domain.ValueObjects;

/// <summary>
/// Value object representing an optional prompt description.
/// Enforces business rules: optional, max 1000 characters when provided.
/// </summary>
public sealed class Description : ValueObject
{
    /// <summary>
    /// Maximum allowed length for a description.
    /// </summary>
    public const int MaxLength = 1000;

    /// <summary>
    /// Gets the description value. Null represents no description.
    /// </summary>
    public string? Value { get; }

    /// <summary>
    /// Gets whether this description has a value.
    /// </summary>
    public bool HasValue => !string.IsNullOrWhiteSpace(Value);

    /// <summary>
    /// Private constructor to enforce use of factory methods.
    /// </summary>
    private Description(string? value)
    {
        Value = value;
    }

    /// <summary>
    /// Creates a new Description with validation.
    /// </summary>
    /// <param name="value">The description text</param>
    /// <returns>A validated Description</returns>
    /// <exception cref="InvalidDescriptionException">Thrown when validation fails</exception>
    public static Description Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidDescriptionException("Description cannot be empty when provided. Use CreateOptional for null values.");

        value = value.Trim();

        if (value.Length > MaxLength)
            throw new InvalidDescriptionException($"Description cannot exceed {MaxLength} characters.");

        return new Description(value);
    }

    /// <summary>
    /// Creates an optional Description that may be null.
    /// </summary>
    /// <param name="value">The optional description text</param>
    /// <returns>A validated Description or null representation</returns>
    /// <exception cref="InvalidDescriptionException">Thrown when validation fails</exception>
    public static Description CreateOptional(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return new Description(null);

        value = value.Trim();

        if (value.Length > MaxLength)
            throw new InvalidDescriptionException($"Description cannot exceed {MaxLength} characters.");

        return new Description(value);
    }

    /// <summary>
    /// Implicit conversion from Description to string.
    /// </summary>
    public static implicit operator string?(Description description) => description.Value;

    /// <summary>
    /// Returns the string representation of the Description.
    /// </summary>
    public override string ToString() => Value ?? string.Empty;

    /// <summary>
    /// Gets the equality components for value object comparison.
    /// </summary>
    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}
