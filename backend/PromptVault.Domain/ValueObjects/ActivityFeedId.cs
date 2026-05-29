namespace PromptVault.Domain.ValueObjects;

/// <summary>
/// Strongly-typed identifier for ActivityFeed aggregate.
/// FEATURE_026: Activity feed.
/// </summary>
public sealed record ActivityFeedId
{
    public Guid Value { get; }

    private ActivityFeedId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("ActivityFeedId cannot be empty", nameof(value));
        
        Value = value;
    }

    public static ActivityFeedId Create(Guid value) => new(value);
    public static ActivityFeedId NewId() => new(Guid.NewGuid());

    public override string ToString() => Value.ToString();

    // Implicit conversions for convenience
    public static implicit operator Guid(ActivityFeedId id) => id.Value;
    public static implicit operator ActivityFeedId(Guid value) => new(value);
}
