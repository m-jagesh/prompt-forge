using PromptVault.Domain.Common;
using PromptVault.Domain.Exceptions;

namespace PromptVault.Domain.ValueObjects;

/// <summary>
/// Value object representing a 1-5 star rating.
/// Enforces business rules: integer between 1 and 5 inclusive.
/// </summary>
public sealed class Rating : ValueObject
{
    /// <summary>
    /// Minimum allowed rating value.
    /// </summary>
    public const int MinValue = 1;

    /// <summary>
    /// Maximum allowed rating value.
    /// </summary>
    public const int MaxValue = 5;

    /// <summary>
    /// Gets the rating value (1-5).
    /// </summary>
    public int Value { get; }

    /// <summary>
    /// Private constructor to enforce use of factory method.
    /// </summary>
    private Rating(int value)
    {
        Value = value;
    }

    /// <summary>
    /// Creates a new Rating with validation.
    /// </summary>
    /// <param name="value">The rating value (1-5)</param>
    /// <returns>A validated Rating</returns>
    /// <exception cref="InvalidRatingException">Thrown when validation fails</exception>
    public static Rating Create(int value)
    {
        if (value < MinValue || value > MaxValue)
            throw new InvalidRatingException($"Rating must be between {MinValue} and {MaxValue}.");

        return new Rating(value);
    }

    /// <summary>
    /// Creates an average rating from a decimal value (for display purposes).
    /// </summary>
    /// <param name="average">The average rating value</param>
    /// <returns>A Rating rounded to nearest integer</returns>
    public static Rating FromAverage(decimal average)
    {
        var rounded = (int)Math.Round(average);
        return Create(Math.Clamp(rounded, MinValue, MaxValue));
    }

    /// <summary>
    /// Implicit conversion from Rating to int.
    /// </summary>
    public static implicit operator int(Rating rating) => rating.Value;

    /// <summary>
    /// Returns the string representation of the Rating.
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
