using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using PromptVault.Domain.ValueObjects;

namespace PromptVault.Infrastructure.Persistence.Converters;

/// <summary>
/// EF Core value converter for Title to string.
/// Converts the Title value object to/from a string primitive for database storage.
/// </summary>
public sealed class TitleConverter : ValueConverter<Title, string>
{
    public TitleConverter()
        : base(
            title => title.Value,
            value => Title.Create(value))
    {
    }
}
