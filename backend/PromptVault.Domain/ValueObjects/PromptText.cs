using PromptVault.Domain.Common;
using PromptVault.Domain.Exceptions;

namespace PromptVault.Domain.ValueObjects;

/// <summary>
/// Value object representing prompt text content.
/// Enforces business rules: required, minimum 10 characters.
/// </summary>
public sealed class PromptText : ValueObject
{
    /// <summary>
    /// Minimum allowed length for prompt text.
    /// </summary>
    public const int MinLength = 10;

    /// <summary>
    /// Gets the prompt text value.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Private constructor to enforce use of factory method.
    /// </summary>
    private PromptText(string value)
    {
        Value = value;
    }

    /// <summary>
    /// Creates a new PromptText with validation.
    /// </summary>
    /// <param name="value">The prompt text content</param>
    /// <returns>A validated PromptText</returns>
    /// <exception cref="InvalidPromptTextException">Thrown when validation fails</exception>
    public static PromptText Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidPromptTextException("Prompt text cannot be null or empty.");

        value = value.Trim();

        if (value.Length < MinLength)
            throw new InvalidPromptTextException($"Prompt text must be at least {MinLength} characters.");

        return new PromptText(value);
    }

    /// <summary>
    /// Implicit conversion from PromptText to string.
    /// </summary>
    public static implicit operator string(PromptText promptText) => promptText.Value;

    /// <summary>
    /// Returns the string representation of the PromptText.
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
