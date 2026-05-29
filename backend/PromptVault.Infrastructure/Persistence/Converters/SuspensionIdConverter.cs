using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using PromptVault.Domain.ValueObjects;

namespace PromptVault.Infrastructure.Persistence.Converters;

/// <summary>
/// EF Core value converter for SuspensionId
/// </summary>
public class SuspensionIdConverter : ValueConverter<SuspensionId, Guid>
{
    public SuspensionIdConverter()
        : base(
            id => id.Value,
            value => SuspensionId.Create(value))
    {
    }
}
