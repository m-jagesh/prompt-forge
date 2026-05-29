using PromptVault.Domain.Common;

namespace PromptVault.Domain.ValueObjects;

/// <summary>
/// Represents optional metadata about a prompt's classification and target usage.
/// Encapsulates prompt type, target AI models, languages, and use case tags.
/// </summary>
public sealed class PromptMetadata : ValueObject
{
    /// <summary>
    /// Gets the type of prompt categorization (e.g., Coding, Writing, Debugging).
    /// </summary>
    public string? PromptType { get; }

    /// <summary>
    /// Gets the AI models this prompt is designed for (e.g., GPT-4, Claude 3).
    /// </summary>
    public IReadOnlyList<string> TargetModels { get; }

    /// <summary>
    /// Gets the programming languages or natural languages (e.g., Python, English).
    /// </summary>
    public IReadOnlyList<string> Languages { get; }

    /// <summary>
    /// Gets the categorization tags (e.g., code-generation, debugging).
    /// </summary>
    public IReadOnlyList<string> UseCaseTags { get; }

    private PromptMetadata(
        string? promptType,
        IReadOnlyList<string> targetModels,
        IReadOnlyList<string> languages,
        IReadOnlyList<string> useCaseTags)
    {
        PromptType = promptType;
        TargetModels = targetModels;
        Languages = languages;
        UseCaseTags = useCaseTags;
    }

    /// <summary>
    /// Creates empty prompt metadata with no classification information.
    /// </summary>
    /// <returns>Empty metadata instance.</returns>
    public static PromptMetadata Empty()
    {
        return new PromptMetadata(
            null,
            Array.Empty<string>(),
            Array.Empty<string>(),
            Array.Empty<string>());
    }

    /// <summary>
    /// Creates prompt metadata with specified classification information.
    /// </summary>
    /// <param name="promptType">The type of prompt (optional).</param>
    /// <param name="targetModels">AI models this prompt targets (optional).</param>
    /// <param name="languages">Programming or natural languages (optional).</param>
    /// <param name="useCaseTags">Categorization tags (optional).</param>
    /// <returns>New metadata instance.</returns>
    public static PromptMetadata Create(
        string? promptType = null,
        IEnumerable<string>? targetModels = null,
        IEnumerable<string>? languages = null,
        IEnumerable<string>? useCaseTags = null)
    {
        // Sanitize and deduplicate collections
        var sanitizedModels = SanitizeCollection(targetModels);
        var sanitizedLanguages = SanitizeCollection(languages);
        var sanitizedTags = SanitizeCollection(useCaseTags);

        return new PromptMetadata(
            string.IsNullOrWhiteSpace(promptType) ? null : promptType.Trim(),
            sanitizedModels,
            sanitizedLanguages,
            sanitizedTags);
    }

    /// <summary>
    /// Creates a new metadata instance with updated use case tags.
    /// </summary>
    /// <param name="useCaseTags">New use case tags.</param>
    /// <returns>New metadata instance with updated tags.</returns>
    public PromptMetadata WithUseCaseTags(IEnumerable<string> useCaseTags)
    {
        return Create(PromptType, TargetModels, Languages, useCaseTags);
    }

    /// <summary>
    /// Creates a new metadata instance with updated prompt type.
    /// </summary>
    /// <param name="promptType">New prompt type.</param>
    /// <returns>New metadata instance with updated type.</returns>
    public PromptMetadata WithPromptType(string? promptType)
    {
        return Create(promptType, TargetModels, Languages, UseCaseTags);
    }

    /// <summary>
    /// Checks if this metadata is empty (no classification information).
    /// </summary>
    /// <returns>True if empty, false otherwise.</returns>
    public bool IsEmpty()
    {
        return PromptType == null &&
               !TargetModels.Any() &&
               !Languages.Any() &&
               !UseCaseTags.Any();
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return PromptType;
        
        foreach (var model in TargetModels)
            yield return model;
        
        foreach (var language in Languages)
            yield return language;
        
        foreach (var tag in UseCaseTags)
            yield return tag;
    }

    private static IReadOnlyList<string> SanitizeCollection(IEnumerable<string>? items)
    {
        if (items == null)
            return Array.Empty<string>();

        return items
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(x => x, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }
}
