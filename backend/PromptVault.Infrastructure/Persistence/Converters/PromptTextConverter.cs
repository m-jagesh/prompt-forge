using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using PromptVault.Domain.ValueObjects;

namespace PromptVault.Infrastructure.Persistence.Converters;

/// <summary>
/// EF Core value converter for PromptText to string.
/// Converts the PromptText value object to/from a string primitive for database storage.
/// </summary>
public sealed class PromptTextConverter : ValueConverter<PromptText, string>
{
    public PromptTextConverter()
        : base(
            promptText => promptText.Value,
            value => PromptText.Create(value))
    {
    }
}
