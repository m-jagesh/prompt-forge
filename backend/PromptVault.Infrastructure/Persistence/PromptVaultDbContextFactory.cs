using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PromptVault.Infrastructure.Persistence;

/// <summary>
/// Design-time factory for creating PromptVaultDbContext instances.
/// Used by EF Core migrations tooling.
/// </summary>
public class PromptVaultDbContextFactory : IDesignTimeDbContextFactory<PromptVaultDbContext>
{
    public PromptVaultDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<PromptVaultDbContext>();
        
        // Use SQLite for migrations (development database)
        var dbPath = Path.Combine(Directory.GetCurrentDirectory(), "..", "PromptVault.Api", "promptvault.db");
        optionsBuilder.UseSqlite($"Data Source={dbPath}");
        
        return new PromptVaultDbContext(optionsBuilder.Options);
    }
}
