using PromptVault.Domain.Common;

namespace PromptVault.Domain.ValueObjects;

/// <summary>
/// Value object representing a strongly-typed UserSuspension identifier
/// </summary>
public sealed class SuspensionId : ValueObject
{
    public Guid Value { get; }

    private SuspensionId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("Suspension ID cannot be empty", nameof(value));

        Value = value;
    }

    public static SuspensionId Create() => new(Guid.NewGuid());

    public static SuspensionId Create(Guid value) => new(value);

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value.ToString();

    public static implicit operator Guid(SuspensionId id) => id.Value;
}
