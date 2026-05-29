using Microsoft.Extensions.Logging;
using PromptVault.Application.Interfaces;
using PromptVault.Contracts.Admin.MetadataConfig;
using PromptVault.Domain.Entities.Configuration;
using PromptVault.Domain.Repositories;

namespace PromptVault.Infrastructure.Services;

/// <summary>
/// Service for managing Programming Language configuration.
/// </summary>
public class ProgrammingLanguageConfigService : IProgrammingLanguageConfigService
{
    private readonly IProgrammingLanguageConfigRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ProgrammingLanguageConfigService> _logger;

    public ProgrammingLanguageConfigService(
        IProgrammingLanguageConfigRepository repository,
        IUnitOfWork unitOfWork,
        ILogger<ProgrammingLanguageConfigService> logger)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ProgrammingLanguageConfigListResponse> GetAllAsync(bool? activeOnly = null, CancellationToken cancellationToken = default)
    {
        var items = await _repository.GetAllAsync(activeOnly, cancellationToken);

        var responses = new List<ProgrammingLanguageConfigResponse>();
        foreach (var item in items)
        {
            var usageCount = await _repository.GetUsageCountAsync(item.Name, cancellationToken);
            responses.Add(MapToResponse(item, usageCount));
        }

        return new ProgrammingLanguageConfigListResponse
        {
            Items = responses,
            TotalCount = responses.Count
        };
    }

    public async Task<ProgrammingLanguageConfigResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var item = await _repository.GetByIdAsync(id, cancellationToken);
        if (item == null)
            return null;

        var usageCount = await _repository.GetUsageCountAsync(item.Name, cancellationToken);
        return MapToResponse(item, usageCount);
    }

    public async Task<ProgrammingLanguageConfigResponse> CreateAsync(CreateProgrammingLanguageRequest request, string adminUserId, CancellationToken cancellationToken = default)
    {
        var existing = await _repository.GetByNameAsync(request.Name, cancellationToken);
        if (existing != null)
        {
            throw new InvalidOperationException($"Programming language with name '{request.Name}' already exists.");
        }

        var allItems = await _repository.GetAllAsync(null, cancellationToken);
        var nextSortOrder = allItems.Any() ? allItems.Max(i => i.SortOrder) + 1 : 0;

        var entity = ProgrammingLanguageConfig.Create(request.Name, request.DisplayName, nextSortOrder);

        await _repository.CreateAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // TODO: Add audit logging

        _logger.LogInformation("Programming language '{Name}' created by admin {AdminId}", request.Name, adminUserId);

        return MapToResponse(entity, 0);
    }

    public async Task<ProgrammingLanguageConfigResponse> UpdateAsync(Guid id, UpdateProgrammingLanguageRequest request, string adminUserId, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.GetByIdAsync(id, cancellationToken);
        if (entity == null)
        {
            throw new InvalidOperationException($"Programming language with ID '{id}' not found.");
        }

        entity.Update(request.DisplayName, request.SortOrder);
        await _repository.UpdateAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // TODO: Add audit logging

        _logger.LogInformation("Programming language '{Name}' updated by admin {AdminId}", entity.Name, adminUserId);

        var usageCount = await _repository.GetUsageCountAsync(entity.Name, cancellationToken);
        return MapToResponse(entity, usageCount);
    }

    public async Task<bool> DeactivateAsync(Guid id, string adminUserId, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.GetByIdAsync(id, cancellationToken);
        if (entity == null)
        {
            return false;
        }

        var usageCount = await _repository.GetUsageCountAsync(entity.Name, cancellationToken);
        if (usageCount > 0)
        {
            throw new InvalidOperationException($"Cannot deactivate programming language '{entity.Name}' because it is used by {usageCount} prompt(s).");
        }

        var success = await _repository.DeactivateAsync(id, cancellationToken);
        if (success)
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // TODO: Add audit logging


            _logger.LogInformation("Programming language '{Name}' deactivated by admin {AdminId}", entity.Name, adminUserId);
        }

        return success;
    }

    public async Task<bool> ReactivateAsync(Guid id, string adminUserId, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.GetByIdAsync(id, cancellationToken);
        if (entity == null)
        {
            return false;
        }

        if (entity.IsActive)
        {
            // Already active, no need to reactivate
            return true;
        }

        entity.Reactivate();
        await _repository.UpdateAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // TODO: Add audit logging

        _logger.LogInformation("Programming language '{Name}' reactivated by admin {AdminId}", entity.Name, adminUserId);

        return true;
    }

    public async Task ReorderAsync(ReorderMetadataRequest request, string adminUserId, CancellationToken cancellationToken = default)
    {
        await _repository.ReorderAsync(request.Ids, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // TODO: Add audit logging

        _logger.LogInformation("Programming languages reordered by admin {AdminId}", adminUserId);
    }

    private static ProgrammingLanguageConfigResponse MapToResponse(ProgrammingLanguageConfig entity, int usageCount)
    {
        return new ProgrammingLanguageConfigResponse
        {
            Id = entity.Id,
            Name = entity.Name,
            DisplayName = entity.DisplayName,
            IsActive = entity.IsActive,
            SortOrder = entity.SortOrder,
            UsageCount = usageCount,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt
        };
    }
}
