using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using PromptVault.Domain.ValueObjects;

namespace PromptVault.Infrastructure.Persistence.Converters;

/// <summary>
/// EF Core value converter for Description to string.
/// Converts the Description value object to/from a nullable string primitive for database storage.
/// </summary>
public sealed class DescriptionConverter : ValueConverter<Description, string?>
{
    public DescriptionConverter()
        : base(
            description => description.Value,
            value => Description.CreateOptional(value))
    {
    }
}
