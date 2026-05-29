using PromptVault.Domain.Common;

namespace PromptVault.Domain.ValueObjects;

/// <summary>
/// Value object representing a strongly-typed Bookmark identifier
/// </summary>
public sealed class BookmarkId : ValueObject
{
    public Guid Value { get; }

    private BookmarkId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("Bookmark ID cannot be empty", nameof(value));

        Value = value;
    }

    public static BookmarkId Create() => new(Guid.NewGuid());

    public static BookmarkId Create(Guid value) => new(value);

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value.ToString();

    public static implicit operator Guid(BookmarkId id) => id.Value;
}
