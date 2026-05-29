using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using PromptVault.Domain.ValueObjects;

namespace PromptVault.Infrastructure.Persistence.Converters;

/// <summary>
/// EF Core value converter for BookmarkId
/// </summary>
public class BookmarkIdConverter : ValueConverter<BookmarkId, Guid>
{
    public BookmarkIdConverter()
        : base(
            id => id.Value,
            value => BookmarkId.Create(value))
    {
    }
}
