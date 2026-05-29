using PromptVault.Domain.ValueObjects;

namespace PromptVault.Domain.Repositories;

/// <summary>
/// Repository interface for Rating entities.
/// TODO Phase 4: Replace object with actual Rating aggregate type.
/// </summary>
public interface IRatingRepository
{
    // Note: Using 'object' as placeholder until Rating aggregate is created in Phase 4
    
    Task<object?> GetByPromptIdAndSessionIdAsync(PromptId promptId, Guid sessionId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<object>> GetByPromptIdAsync(PromptId promptId, CancellationToken cancellationToken = default);
    Task<decimal?> CalculateAverageAsync(PromptId promptId, CancellationToken cancellationToken = default);
    Task<int> GetCountAsync(PromptId promptId, CancellationToken cancellationToken = default);
    Task AddAsync(object rating, CancellationToken cancellationToken = default);
    void Update(object rating);
    void Delete(object rating);
}
