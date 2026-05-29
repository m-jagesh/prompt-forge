using PromptVault.Domain.Common;

namespace PromptVault.Domain.ValueObjects;

/// <summary>
/// Value object representing the frequency of email notifications.
/// </summary>
public sealed class NotificationFrequency : ValueObject
{
    /// <summary>
    /// Gets the frequency value.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Send notifications immediately as events occur.
    /// </summary>
    public static NotificationFrequency Immediate => new("Immediate");

    /// <summary>
    /// Batch notifications and send once daily.
    /// </summary>
    public static NotificationFrequency Daily => new("Daily");

    /// <summary>
    /// Batch notifications and send once weekly.
    /// </summary>
    public static NotificationFrequency Weekly => new("Weekly");

    /// <summary>
    /// Notifications are disabled for this type.
    /// </summary>
    public static NotificationFrequency Disabled => new("Disabled");

    /// <summary>
    /// Private constructor to enforce use of static factory properties.
    /// </summary>
    private NotificationFrequency(string value)
    {
        Value = value;
    }

    /// <summary>
    /// Creates a NotificationFrequency from a string value.
    /// </summary>
    /// <param name="value">The frequency value (Immediate, Daily, Weekly, Disabled)</param>
    /// <returns>A NotificationFrequency instance</returns>
    /// <exception cref="ArgumentException">Thrown when the value is not a valid frequency</exception>
    public static NotificationFrequency FromString(string value)
    {
        return value?.ToLowerInvariant() switch
        {
            "immediate" => Immediate,
            "daily" => Daily,
            "weekly" => Weekly,
            "disabled" => Disabled,
            _ => throw new ArgumentException($"Invalid notification frequency: {value}", nameof(value))
        };
    }

    /// <summary>
    /// Implicit conversion to string.
    /// </summary>
    public static implicit operator string(NotificationFrequency frequency) => frequency.Value;

    /// <summary>
    /// Returns the string representation of the frequency.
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
