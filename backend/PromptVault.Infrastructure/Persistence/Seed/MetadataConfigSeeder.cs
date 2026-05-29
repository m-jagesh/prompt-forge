using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PromptVault.Domain.Entities.Configuration;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Infrastructure.Persistence.Seed;

/// <summary>
/// Seeder for metadata configuration tables (Prompt Types, AI Models, Programming Languages)
/// EPIC_03: Admin Metadata Configuration Management
/// </summary>
public static class MetadataConfigSeeder
{
    /// <summary>
    /// Seeds the database with initial metadata configuration
    /// </summary>
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        var scopeFactory = serviceProvider.GetRequiredService<IServiceScopeFactory>();
        using var scope = scopeFactory.CreateScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<PromptVaultDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<PromptVaultDbContext>>();

        logger.LogInformation("Seeding metadata configuration...");

        await SeedPromptTypesAsync(dbContext, logger);
        await SeedAiModelsAsync(dbContext, logger);
        await SeedProgrammingLanguagesAsync(dbContext, logger);

        logger.LogInformation("Metadata configuration seeding completed");
    }

    /// <summary>
    /// Seeds initial prompt types with icons matching the current hardcoded constants
    /// </summary>
    private static async Task SeedPromptTypesAsync(PromptVaultDbContext context, ILogger logger)
    {
        // Check if prompt types already exist
        if (await context.PromptTypesConfig.AnyAsync())
        {
            logger.LogInformation("Prompt types already seeded, skipping");
            return;
        }

        logger.LogInformation("Seeding prompt types...");
        var promptTypes = new List<PromptTypeConfig>
        {
            PromptTypeConfig.Create("Coding", "Coding", "Ì≤ª", 0),
            PromptTypeConfig.Create("Writing", "Writing", "‚úçÔ∏è", 1),
            PromptTypeConfig.Create("Brainstorming", "Brainstorming", "Ì≤°", 2),
            PromptTypeConfig.Create("Code Review", "Code Review", "Ì¥ç", 3),
            PromptTypeConfig.Create("Documentation", "Documentation", "Ì≥ö", 4),
            PromptTypeConfig.Create("Debugging", "Debugging", "Ì∞õ", 5),
            PromptTypeConfig.Create("Refactoring", "Refactoring", "Ì¥®", 6),
            PromptTypeConfig.Create("Testing", "Testing", "Ì∑™", 7),
            PromptTypeConfig.Create("Architecture", "Architecture", "ÌøóÔ∏è", 8),
            PromptTypeConfig.Create("Learning", "Learning", "Ìæì", 9),
            PromptTypeConfig.Create("Translation", "Translation", "Ìºê", 10),
            PromptTypeConfig.Create("Explanation", "Explanation", "Ì≤¨", 11),
            PromptTypeConfig.Create("Optimization", "Optimization", "‚ö°", 12),
            PromptTypeConfig.Create("Analysis", "Analysis", "Ì≥ä", 13)
        };

        await context.PromptTypesConfig.AddRangeAsync(promptTypes);
        await context.SaveChangesAsync();
        logger.LogInformation("Seeded {Count} prompt types", promptTypes.Count);
    }

    /// <summary>
    /// Seeds initial AI models with common models
    /// </summary>
    private static async Task SeedAiModelsAsync(PromptVaultDbContext context, ILogger logger)
    {
        // Check if AI models already exist
        if (await context.AiModelsConfig.AnyAsync())
        {
            logger.LogInformation("AI models already seeded, skipping");
            return;
        }

        logger.LogInformation("Seeding AI models...");
        var aiModels = new List<AiModelConfig>
        {
            // OpenAI Models
            AiModelConfig.Create("GPT-4", "GPT-4", 0),
            AiModelConfig.Create("GPT-4 Turbo", "GPT-4 Turbo", 1),
            AiModelConfig.Create("GPT-3.5", "GPT-3.5", 2),
            AiModelConfig.Create("GPT-3.5 Turbo", "GPT-3.5 Turbo", 3),
            
            // Anthropic Models
            AiModelConfig.Create("Claude 3 Opus", "Claude 3 Opus", 4),
            AiModelConfig.Create("Claude 3 Sonnet", "Claude 3 Sonnet", 5),
            AiModelConfig.Create("Claude 3 Haiku", "Claude 3 Haiku", 6),
            AiModelConfig.Create("Claude 2", "Claude 2", 7),
            
            // Google Models
            AiModelConfig.Create("Gemini Pro", "Gemini Pro", 8),
            AiModelConfig.Create("Gemini Ultra", "Gemini Ultra", 9),
            AiModelConfig.Create("PaLM 2", "PaLM 2", 10),
            
            // Meta Models
            AiModelConfig.Create("Llama 2", "Llama 2", 11),
            AiModelConfig.Create("Llama 3", "Llama 3", 12),
            
            // Other Models
            AiModelConfig.Create("Mistral", "Mistral", 13),
            AiModelConfig.Create("Mixtral", "Mixtral", 14),
            AiModelConfig.Create("Codex", "Codex", 15),
            AiModelConfig.Create("DALL-E", "DALL-E", 16),
            AiModelConfig.Create("Midjourney", "Midjourney", 17),
            AiModelConfig.Create("Stable Diffusion", "Stable Diffusion", 18),
            AiModelConfig.Create("Other", "Other", 19)
        };

        await context.AiModelsConfig.AddRangeAsync(aiModels);
        await context.SaveChangesAsync();
        logger.LogInformation("Seeded {Count} AI models", aiModels.Count);
    }

    /// <summary>
    /// Seeds initial programming languages
    /// </summary>
    private static async Task SeedProgrammingLanguagesAsync(PromptVaultDbContext context, ILogger logger)
    {
        // Check if programming languages already exist
        if (await context.ProgrammingLanguagesConfig.AnyAsync())
        {
            logger.LogInformation("Programming languages already seeded, skipping");
            return;
        }

        logger.LogInformation("Seeding programming languages...");
        var languages = new List<ProgrammingLanguageConfig>
        {
            // Popular Languages (alphabetical)
            ProgrammingLanguageConfig.Create("C", "C", 0),
            ProgrammingLanguageConfig.Create("C++", "C++", 1),
            ProgrammingLanguageConfig.Create("C#", "C#", 2),
            ProgrammingLanguageConfig.Create("Dart", "Dart", 3),
            ProgrammingLanguageConfig.Create("Go", "Go", 4),
            ProgrammingLanguageConfig.Create("Java", "Java", 5),
            ProgrammingLanguageConfig.Create("JavaScript", "JavaScript", 6),
            ProgrammingLanguageConfig.Create("Kotlin", "Kotlin", 7),
            ProgrammingLanguageConfig.Create("PHP", "PHP", 8),
            ProgrammingLanguageConfig.Create("Python", "Python", 9),
            ProgrammingLanguageConfig.Create("R", "R", 10),
            ProgrammingLanguageConfig.Create("Ruby", "Ruby", 11),
            ProgrammingLanguageConfig.Create("Rust", "Rust", 12),
            ProgrammingLanguageConfig.Create("Scala", "Scala", 13),
            ProgrammingLanguageConfig.Create("Swift", "Swift", 14),
            ProgrammingLanguageConfig.Create("TypeScript", "TypeScript", 15),
            
            // Query/Markup Languages
            ProgrammingLanguageConfig.Create("SQL", "SQL", 16),
            ProgrammingLanguageConfig.Create("HTML", "HTML", 17),
            ProgrammingLanguageConfig.Create("CSS", "CSS", 18),
            
            // Other
            ProgrammingLanguageConfig.Create("Shell/Bash", "Shell/Bash", 19),
            ProgrammingLanguageConfig.Create("PowerShell", "PowerShell", 20),
            ProgrammingLanguageConfig.Create("Other", "Other", 21)
        };

        await context.ProgrammingLanguagesConfig.AddRangeAsync(languages);
        await context.SaveChangesAsync();
        logger.LogInformation("Seeded {Count} programming languages", languages.Count);
    }
}
