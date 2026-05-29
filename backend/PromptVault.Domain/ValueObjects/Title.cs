using PromptVault.Domain.Common;
using PromptVault.Domain.Exceptions;

namespace PromptVault.Domain.ValueObjects;

/// <summary>
/// Value object representing a prompt title.
/// Enforces business rules: required, max 200 characters.
/// </summary>
public sealed class Title : ValueObject
{
    /// <summary>
    /// Maximum allowed length for a title.
    /// </summary>
    public const int MaxLength = 200;

    /// <summary>
    /// Gets the title value.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Private constructor to enforce use of factory method.
    /// </summary>
    private Title(string value)
    {
        Value = value;
    }

    /// <summary>
    /// Creates a new Title with validation.
    /// </summary>
    /// <param name="value">The title text</param>
    /// <returns>A validated Title</returns>
    /// <exception cref="InvalidTitleException">Thrown when validation fails</exception>
    public static Title Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidTitleException("Title cannot be null or empty.");

        value = value.Trim();

        if (value.Length > MaxLength)
            throw new InvalidTitleException($"Title cannot exceed {MaxLength} characters.");

        return new Title(value);
    }

    /// <summary>
    /// Implicit conversion from Title to string.
    /// </summary>
    public static implicit operator string(Title title) => title.Value;

    /// <summary>
    /// Returns the string representation of the Title.
    /// </summary>
    public override string ToString() => Value;

    /// <summary>
    /// Gets the equality components for value object comparison.
    /// </summary>
    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}
