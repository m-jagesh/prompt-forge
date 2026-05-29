using PromptVault.Domain.Entities.Configuration;

namespace PromptVault.Domain.Repositories;

/// <summary>
/// Generic repository interface for managing metadata configuration entities.
/// </summary>
/// <typeparam name="T">The metadata configuration entity type</typeparam>
public interface IMetadataConfigRepository<T> where T : class
{
    /// <summary>
    /// Gets all metadata configuration items.
    /// </summary>
    /// <param name="activeOnly">If true, returns only active items</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of metadata configuration items ordered by sort order</returns>
    Task<List<T>> GetAllAsync(bool? activeOnly = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a metadata configuration item by its ID.
    /// </summary>
    /// <param name="id">The configuration item ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The configuration item, or null if not found</returns>
    Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a metadata configuration item by its name (case-insensitive).
    /// </summary>
    /// <param name="name">The configuration item name</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The configuration item, or null if not found</returns>
    Task<T?> GetByNameAsync(string name, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a new metadata configuration item.
    /// </summary>
    /// <param name="entity">The entity to create</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task CreateAsync(T entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing metadata configuration item.
    /// </summary>
    /// <param name="entity">The entity to update</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task UpdateAsync(T entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deactivates a metadata configuration item (soft delete).
    /// </summary>
    /// <param name="id">The configuration item ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if deactivated successfully, false if not found or validation failed</returns>
    Task<bool> DeactivateAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the usage count for a metadata configuration item (number of prompts using it).
    /// </summary>
    /// <param name="name">The configuration item name</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The number of prompts using this metadata</returns>
    Task<int> GetUsageCountAsync(string name, CancellationToken cancellationToken = default);

    /// <summary>
    /// Reorders metadata configuration items.
    /// </summary>
    /// <param name="orderedIds">List of IDs in the new desired order</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task ReorderAsync(List<Guid> orderedIds, CancellationToken cancellationToken = default);
}

/// <summary>
/// Specific repository interface for Prompt Type configuration.
/// </summary>
public interface IPromptTypeConfigRepository : IMetadataConfigRepository<PromptTypeConfig>
{
}

/// <summary>
/// Specific repository interface for AI Model configuration.
/// </summary>
public interface IAiModelConfigRepository : IMetadataConfigRepository<AiModelConfig>
{
}

/// <summary>
/// Specific repository interface for Programming Language configuration.
/// </summary>
public interface IProgrammingLanguageConfigRepository : IMetadataConfigRepository<ProgrammingLanguageConfig>
{
}
