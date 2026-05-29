using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using PromptVault.Domain.ValueObjects;

namespace PromptVault.Infrastructure.Persistence.Converters;

/// <summary>
/// EF Core value converter for PromptId to Guid.
/// Converts the strongly-typed PromptId value object to/from a Guid primitive for database storage.
/// </summary>
public sealed class PromptIdConverter : ValueConverter<PromptId, Guid>
{
    public PromptIdConverter()
        : base(
            promptId => (Guid)promptId,
            guid => PromptId.Create(guid))
    {
    }
}
