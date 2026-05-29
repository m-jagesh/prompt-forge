using PromptVault.Domain.Common;

namespace PromptVault.Domain.ValueObjects;

/// <summary>
/// Value object representing a strongly-typed ModerationFlag identifier
/// </summary>
public sealed class ModerationFlagId : ValueObject
{
    public Guid Value { get; }

    private ModerationFlagId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("ModerationFlag ID cannot be empty", nameof(value));

        Value = value;
    }

    public static ModerationFlagId Create() => new(Guid.NewGuid());

    public static ModerationFlagId Create(Guid value) => new(value);

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value.ToString();

    public static implicit operator Guid(ModerationFlagId id) => id.Value;
}
