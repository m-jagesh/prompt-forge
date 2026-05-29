using Microsoft.Extensions.Logging;
using PromptVault.Application.Interfaces;
using PromptVault.Contracts.Admin.MetadataConfig;
using PromptVault.Domain.Entities.Configuration;
using PromptVault.Domain.Repositories;

namespace PromptVault.Infrastructure.Services;

/// <summary>
/// Service for managing Prompt Type configuration.
/// </summary>
public class PromptTypeConfigService : IPromptTypeConfigService
{
    private readonly IPromptTypeConfigRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<PromptTypeConfigService> _logger;

    public PromptTypeConfigService(
        IPromptTypeConfigRepository repository,
        IUnitOfWork unitOfWork,
        ILogger<PromptTypeConfigService> logger)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<PromptTypeConfigListResponse> GetAllAsync(bool? activeOnly = null, CancellationToken cancellationToken = default)
    {
        var items = await _repository.GetAllAsync(activeOnly, cancellationToken);

        var responses = new List<PromptTypeConfigResponse>();
        foreach (var item in items)
        {
            var usageCount = await _repository.GetUsageCountAsync(item.Name, cancellationToken);
            responses.Add(MapToResponse(item, usageCount));
        }

        return new PromptTypeConfigListResponse
        {
            Items = responses,
            TotalCount = responses.Count
        };
    }

    public async Task<PromptTypeConfigResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var item = await _repository.GetByIdAsync(id, cancellationToken);
        if (item == null)
            return null;

        var usageCount = await _repository.GetUsageCountAsync(item.Name, cancellationToken);
        return MapToResponse(item, usageCount);
    }

    public async Task<PromptTypeConfigResponse> CreateAsync(CreatePromptTypeRequest request, string adminUserId, CancellationToken cancellationToken = default)
    {
        // Check for duplicate name
        var existing = await _repository.GetByNameAsync(request.Name, cancellationToken);
        if (existing != null)
        {
            throw new InvalidOperationException($"Prompt type with name '{request.Name}' already exists.");
        }

        // Get next sort order
        var allItems = await _repository.GetAllAsync(null, cancellationToken);
        var nextSortOrder = allItems.Any() ? allItems.Max(i => i.SortOrder) + 1 : 0;

        var entity = PromptTypeConfig.Create(
            request.Name,
            request.DisplayName,
            request.IconEmoji,
            nextSortOrder);

        await _repository.CreateAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Audit log
        // TODO: Add audit logging

        _logger.LogInformation("Prompt type '{Name}' created by admin {AdminId}", request.Name, adminUserId);

        return MapToResponse(entity, 0);
    }

    public async Task<PromptTypeConfigResponse> UpdateAsync(Guid id, UpdatePromptTypeRequest request, string adminUserId, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.GetByIdAsync(id, cancellationToken);
        if (entity == null)
        {
            throw new InvalidOperationException($"Prompt type with ID '{id}' not found.");
        }

        entity.Update(request.DisplayName, request.IconEmoji, request.SortOrder);
        await _repository.UpdateAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Audit log
        // TODO: Add audit logging

        _logger.LogInformation("Prompt type '{Name}' updated by admin {AdminId}", entity.Name, adminUserId);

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

        // Check usage
        var usageCount = await _repository.GetUsageCountAsync(entity.Name, cancellationToken);
        if (usageCount > 0)
        {
            throw new InvalidOperationException($"Cannot deactivate prompt type '{entity.Name}' because it is used by {usageCount} prompt(s).");
        }

        var success = await _repository.DeactivateAsync(id, cancellationToken);
        if (success)
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Audit log
            // TODO: Add audit logging


            _logger.LogInformation("Prompt type '{Name}' deactivated by admin {AdminId}", entity.Name, adminUserId);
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

        _logger.LogInformation("Prompt type '{Name}' reactivated by admin {AdminId}", entity.Name, adminUserId);

        return true;
    }

    public async Task ReorderAsync(ReorderMetadataRequest request, string adminUserId, CancellationToken cancellationToken = default)
    {
        await _repository.ReorderAsync(request.Ids, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Audit log
        // TODO: Add audit logging

        _logger.LogInformation("Prompt types reordered by admin {AdminId}", adminUserId);
    }

    private static PromptTypeConfigResponse MapToResponse(PromptTypeConfig entity, int usageCount)
    {
        return new PromptTypeConfigResponse
        {
            Id = entity.Id,
            Name = entity.Name,
            DisplayName = entity.DisplayName,
            IconEmoji = entity.IconEmoji,
            IsActive = entity.IsActive,
            SortOrder = entity.SortOrder,
            UsageCount = usageCount,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt
        };
    }
}
