using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using PromptVault.Domain.ValueObjects;

namespace PromptVault.Infrastructure.Persistence.Converters;

/// <summary>
/// EF Core value converter for ModerationFlagId
/// </summary>
public class ModerationFlagIdConverter : ValueConverter<ModerationFlagId, Guid>
{
    public ModerationFlagIdConverter()
        : base(
            id => id.Value,
            value => ModerationFlagId.Create(value))
    {
    }
}
