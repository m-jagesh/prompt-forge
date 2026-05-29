using Microsoft.EntityFrameworkCore;
using PromptVault.Domain.Entities.Configuration;
using PromptVault.Domain.Repositories;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Infrastructure.Repositories;

/// <summary>
/// Generic repository implementation for metadata configuration entities.
/// </summary>
/// <typeparam name="T">The metadata configuration entity type</typeparam>
public abstract class MetadataConfigRepository<T> : IMetadataConfigRepository<T>
    where T : class
{
    protected readonly PromptVaultDbContext _context;
    protected readonly DbSet<T> _dbSet;

    protected MetadataConfigRepository(PromptVaultDbContext context, DbSet<T> dbSet)
    {
        _context = context;
        _dbSet = dbSet;
    }

    public virtual async Task<List<T>> GetAllAsync(bool? activeOnly = null, CancellationToken cancellationToken = default)
    {
        var query = _dbSet.AsNoTracking();

        if (activeOnly.HasValue)
        {
            query = query.Where(GetIsActiveExpression(activeOnly.Value));
        }

        // Order by SortOrder
        query = query.OrderBy(GetSortOrderExpression());

        return await query.ToListAsync(cancellationToken);
    }

    public virtual async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet.FindAsync(new object[] { id }, cancellationToken);
    }

    public virtual async Task<T?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        // Use case-insensitive search
        var items = await _dbSet.AsNoTracking().ToListAsync(cancellationToken);
        return items.FirstOrDefault(e => GetNameValue(e).Equals(name, StringComparison.OrdinalIgnoreCase));
    }

    public virtual async Task CreateAsync(T entity, CancellationToken cancellationToken = default)
    {
        await _dbSet.AddAsync(entity, cancellationToken);
    }

    public virtual async Task UpdateAsync(T entity, CancellationToken cancellationToken = default)
    {
        _dbSet.Update(entity);
        await Task.CompletedTask;
    }

    public virtual async Task<bool> DeactivateAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await GetByIdAsync(id, cancellationToken);
        if (entity == null)
            return false;

        // Check usage before deactivating
        var name = GetNameValue(entity);
        var usageCount = await GetUsageCountAsync(name, cancellationToken);

        if (usageCount > 0)
        {
            // Don't allow deactivation if in use
            // The service layer should handle this validation and return appropriate error
            return false;
        }

        // Call the Deactivate method on the entity
        CallDeactivateMethod(entity);

        // Mark entity as modified for EF Core change tracking
        _dbSet.Update(entity);

        return true;
    }

    public abstract Task<int> GetUsageCountAsync(string name, CancellationToken cancellationToken = default);

    public virtual async Task ReorderAsync(List<Guid> orderedIds, CancellationToken cancellationToken = default)
    {
        for (int i = 0; i < orderedIds.Count; i++)
        {
            var entity = await GetByIdAsync(orderedIds[i], cancellationToken);
            if (entity != null)
            {
                SetSortOrder(entity, i);
            }
        }
    }

    // Abstract methods to be implemented by specific repositories
    protected abstract System.Linq.Expressions.Expression<Func<T, bool>> GetIsActiveExpression(bool isActive);
    protected abstract System.Linq.Expressions.Expression<Func<T, int>> GetSortOrderExpression();
    protected abstract System.Linq.Expressions.Expression<Func<T, bool>> GetNameExpression(string name);
    protected abstract string GetNameValue(T entity);
    protected abstract void SetSortOrder(T entity, int sortOrder);
    protected abstract void CallDeactivateMethod(T entity);
}

/// <summary>
/// Repository implementation for Prompt Type configuration.
/// </summary>
public class PromptTypeConfigRepository : MetadataConfigRepository<PromptTypeConfig>, IPromptTypeConfigRepository
{
    public PromptTypeConfigRepository(PromptVaultDbContext context)
        : base(context, context.PromptTypesConfig)
    {
    }

    public override async Task<int> GetUsageCountAsync(string name, CancellationToken cancellationToken = default)
    {
        // Query prompts where PromptType matches the name (case-insensitive)
        // Use EF.Functions.Like for case-insensitive comparison
        return await _context.Prompts
            .AsNoTracking()
            .CountAsync(p => p.Metadata != null &&
                            p.Metadata.PromptType != null &&
                            EF.Functions.Like(p.Metadata.PromptType, name),
                        cancellationToken);
    }

    protected override System.Linq.Expressions.Expression<Func<PromptTypeConfig, bool>> GetIsActiveExpression(bool isActive)
    {
        return e => e.IsActive == isActive;
    }

    protected override System.Linq.Expressions.Expression<Func<PromptTypeConfig, int>> GetSortOrderExpression()
    {
        return e => e.SortOrder;
    }

    protected override System.Linq.Expressions.Expression<Func<PromptTypeConfig, bool>> GetNameExpression(string name)
    {
        // Use case-insensitive comparison that EF Core can translate
        return e => e.Name == name;
    }

    protected override string GetNameValue(PromptTypeConfig entity)
    {
        return entity.Name;
    }

    protected override void SetSortOrder(PromptTypeConfig entity, int sortOrder)
    {
        entity.UpdateSortOrder(sortOrder);
    }

    protected override void CallDeactivateMethod(PromptTypeConfig entity)
    {
        entity.Deactivate();
    }
}

/// <summary>
/// Repository implementation for AI Model configuration.
/// </summary>
public class AiModelConfigRepository : MetadataConfigRepository<AiModelConfig>, IAiModelConfigRepository
{
    public AiModelConfigRepository(PromptVaultDbContext context)
        : base(context, context.AiModelsConfig)
    {
    }

    public override async Task<int> GetUsageCountAsync(string name, CancellationToken cancellationToken = default)
    {
        // Query prompts where TargetModels contains the name (case-insensitive)
        // Since TargetModels is a collection, we need to evaluate on client side
        var prompts = await _context.Prompts
            .AsNoTracking()
            .Where(p => p.Metadata != null && p.Metadata.TargetModels != null)
            .Select(p => p.Metadata!.TargetModels)
            .ToListAsync(cancellationToken);

        return prompts.Count(models => models.Any(m =>
            string.Equals(m, name, StringComparison.OrdinalIgnoreCase)));
    }

    protected override System.Linq.Expressions.Expression<Func<AiModelConfig, bool>> GetIsActiveExpression(bool isActive)
    {
        return e => e.IsActive == isActive;
    }

    protected override System.Linq.Expressions.Expression<Func<AiModelConfig, int>> GetSortOrderExpression()
    {
        return e => e.SortOrder;
    }

    protected override System.Linq.Expressions.Expression<Func<AiModelConfig, bool>> GetNameExpression(string name)
    {
        // Use case-insensitive comparison that EF Core can translate
        return e => e.Name == name;
    }

    protected override string GetNameValue(AiModelConfig entity)
    {
        return entity.Name;
    }

    protected override void SetSortOrder(AiModelConfig entity, int sortOrder)
    {
        entity.UpdateSortOrder(sortOrder);
    }

    protected override void CallDeactivateMethod(AiModelConfig entity)
    {
        entity.Deactivate();
    }
}

/// <summary>
/// Repository implementation for Programming Language configuration.
/// </summary>
public class ProgrammingLanguageConfigRepository : MetadataConfigRepository<ProgrammingLanguageConfig>, IProgrammingLanguageConfigRepository
{
    public ProgrammingLanguageConfigRepository(PromptVaultDbContext context)
        : base(context, context.ProgrammingLanguagesConfig)
    {
    }

    public override async Task<int> GetUsageCountAsync(string name, CancellationToken cancellationToken = default)
    {
        // Query prompts where Languages contains the name (case-insensitive)
        // Since Languages is a collection, we need to evaluate on client side
        var prompts = await _context.Prompts
            .AsNoTracking()
            .Where(p => p.Metadata != null && p.Metadata.Languages != null)
            .Select(p => p.Metadata!.Languages)
            .ToListAsync(cancellationToken);

        return prompts.Count(languages => languages.Any(l =>
            string.Equals(l, name, StringComparison.OrdinalIgnoreCase)));
    }

    protected override System.Linq.Expressions.Expression<Func<ProgrammingLanguageConfig, bool>> GetIsActiveExpression(bool isActive)
    {
        return e => e.IsActive == isActive;
    }

    protected override System.Linq.Expressions.Expression<Func<ProgrammingLanguageConfig, int>> GetSortOrderExpression()
    {
        return e => e.SortOrder;
    }

    protected override System.Linq.Expressions.Expression<Func<ProgrammingLanguageConfig, bool>> GetNameExpression(string name)
    {
        // Use case-insensitive comparison that EF Core can translate
        return e => e.Name == name;
    }

    protected override string GetNameValue(ProgrammingLanguageConfig entity)
    {
        return entity.Name;
    }

    protected override void SetSortOrder(ProgrammingLanguageConfig entity, int sortOrder)
    {
        entity.UpdateSortOrder(sortOrder);
    }

    protected override void CallDeactivateMethod(ProgrammingLanguageConfig entity)
    {
        entity.Deactivate();
    }
}
