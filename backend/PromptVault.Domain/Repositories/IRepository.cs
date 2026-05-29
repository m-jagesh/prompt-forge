namespace PromptVault.Domain.Repositories;

/// <summary>
/// Base repository interface for aggregate roots.
/// Provides common CRUD operations.
/// </summary>
/// <typeparam name="TAggregate">The aggregate root type</typeparam>
/// <typeparam name="TId">The aggregate root ID type</typeparam>
public interface IRepository<TAggregate, TId>
    where TAggregate : class
    where TId : notnull
{
    /// <summary>
    /// Gets an aggregate by its unique identifier.
    /// </summary>
    /// <param name="id">The aggregate ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The aggregate if found, null otherwise</returns>
    Task<TAggregate?> GetByIdAsync(TId id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets an aggregate by its unique identifier without tracking changes.
    /// Use for read-only operations.
    /// </summary>
    /// <param name="id">The aggregate ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The aggregate if found, null otherwise</returns>
    Task<TAggregate?> GetByIdNoTrackingAsync(TId id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a new aggregate to the repository.
    /// </summary>
    /// <param name="aggregate">The aggregate to add</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task AddAsync(TAggregate aggregate, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing aggregate.
    /// </summary>
    /// <param name="aggregate">The aggregate to update</param>
    void Update(TAggregate aggregate);

    /// <summary>
    /// Deletes an aggregate from the repository.
    /// </summary>
    /// <param name="aggregate">The aggregate to delete</param>
    void Delete(TAggregate aggregate);

    /// <summary>
    /// Checks if an aggregate with the specified ID exists.
    /// </summary>
    /// <param name="id">The aggregate ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if the aggregate exists, false otherwise</returns>
    Task<bool> ExistsAsync(TId id, CancellationToken cancellationToken = default);
}
