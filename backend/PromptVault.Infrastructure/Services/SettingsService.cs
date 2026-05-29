using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PromptVault.Contracts.Admin.Requests;
using PromptVault.Contracts.Admin.Responses;
using PromptVault.Domain.Repositories;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Infrastructure.Services;

/// <summary>
/// Simple exception for not found resources
/// </summary>
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }
}

/// <summary>
/// Simple exception for validation failures
/// </summary>
public class ValidationException : Exception
{
    public ValidationException(string message) : base(message) { }
}

/// <summary>
/// Application service for managing site settings and feature flags
/// </summary>
public class SettingsService
{
    private readonly PromptVaultDbContext _dbContext;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<SettingsService> _logger;

    public SettingsService(
        PromptVaultDbContext dbContext,
        IUnitOfWork unitOfWork,
        ILogger<SettingsService> logger)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    #region Site Settings

    /// <summary>
    /// Get all site settings, optionally filtered by category
    /// </summary>
    public async Task<SiteSettingsResponse> GetAllSettingsAsync(string? category = null, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.SiteSettings.AsQueryable();

        if (!string.IsNullOrEmpty(category))
        {
            query = query.Where(s => s.Category == category);
        }

        var settings = await query
            .Include(s => s.UpdatedByUser)
            .OrderBy(s => s.Category)
            .ThenBy(s => s.Key)
            .ToListAsync(cancellationToken);

        var categories = await _dbContext.SiteSettings
            .Select(s => s.Category)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync(cancellationToken);

        return new SiteSettingsResponse
        {
            Settings = settings.Select(MapToSettingResponse).ToList(),
            TotalCount = settings.Count,
            Categories = categories
        };
    }

    /// <summary>
    /// Get a specific setting by key
    /// </summary>
    public async Task<SiteSettingResponse> GetSettingByKeyAsync(string key, CancellationToken cancellationToken = default)
    {
        var setting = await _dbContext.SiteSettings
            .Include(s => s.UpdatedByUser)
            .FirstOrDefaultAsync(s => s.Key == key, cancellationToken);

        if (setting == null)
        {
            throw new NotFoundException($"Setting with key '{key}' not found");
        }

        return MapToSettingResponse(setting);
    }

    /// <summary>
    /// Update an existing setting value
    /// </summary>
    public async Task<SiteSettingResponse> UpdateSettingAsync(
        string key, 
        UpdateSiteSettingRequest request, 
        string userId,
        CancellationToken cancellationToken = default)
    {
        var setting = await _dbContext.SiteSettings
            .FirstOrDefaultAsync(s => s.Key == key, cancellationToken);

        if (setting == null)
        {
            throw new NotFoundException($"Setting with key '{key}' not found");
        }

        // Validate value based on type
        ValidateSettingValue(setting.ValueType, request.Value);

        setting.Value = request.Value;
        setting.UpdatedAt = DateTime.UtcNow;
        setting.UpdatedBy = userId;

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Setting {Key} updated by user {UserId}", key, userId);

        // Reload with user info
        await _dbContext.Entry(setting).Reference(s => s.UpdatedByUser).LoadAsync(cancellationToken);

        return MapToSettingResponse(setting);
    }

    /// <summary>
    /// Create a new setting
    /// </summary>
    public async Task<SiteSettingResponse> CreateSettingAsync(
        CreateSiteSettingRequest request,
        string userId,
        CancellationToken cancellationToken = default)
    {
        // Check if key already exists
        var exists = await _dbContext.SiteSettings
            .AnyAsync(s => s.Key == request.Key, cancellationToken);

        if (exists)
        {
            throw new ValidationException($"Setting with key '{request.Key}' already exists");
        }

        // Validate value based on type
        ValidateSettingValue(request.ValueType, request.Value);

        var setting = new SiteSetting
        {
            Key = request.Key,
            Value = request.Value,
            ValueType = request.ValueType,
            Category = request.Category,
            Description = request.Description,
            IsPublic = request.IsPublic,
            IsSensitive = request.IsSensitive,
            UpdatedAt = DateTime.UtcNow,
            UpdatedBy = userId
        };

        _dbContext.SiteSettings.Add(setting);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Setting {Key} created by user {UserId}", request.Key, userId);

        // Reload with user info
        await _dbContext.Entry(setting).Reference(s => s.UpdatedByUser).LoadAsync(cancellationToken);

        return MapToSettingResponse(setting);
    }

    /// <summary>
    /// Delete a setting by key
    /// </summary>
    public async Task DeleteSettingAsync(string key, CancellationToken cancellationToken = default)
    {
        var setting = await _dbContext.SiteSettings
            .FirstOrDefaultAsync(s => s.Key == key, cancellationToken);

        if (setting == null)
        {
            throw new NotFoundException($"Setting with key '{key}' not found");
        }

        _dbContext.SiteSettings.Remove(setting);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Setting {Key} deleted", key);
    }

    #endregion

    #region Feature Flags

    /// <summary>
    /// Get all feature flags
    /// </summary>
    public async Task<FeatureFlagsResponse> GetAllFeatureFlagsAsync(CancellationToken cancellationToken = default)
    {
        var flags = await _dbContext.FeatureFlags
            .Include(f => f.UpdatedByUser)
            .OrderBy(f => f.Name)
            .ToListAsync(cancellationToken);

        return new FeatureFlagsResponse
        {
            Flags = flags.Select(MapToFlagResponse).ToList(),
            TotalCount = flags.Count,
            EnabledCount = flags.Count(f => f.IsEnabled)
        };
    }

    /// <summary>
    /// Get a specific feature flag by key
    /// </summary>
    public async Task<FeatureFlagResponse> GetFeatureFlagByKeyAsync(string key, CancellationToken cancellationToken = default)
    {
        var flag = await _dbContext.FeatureFlags
            .Include(f => f.UpdatedByUser)
            .FirstOrDefaultAsync(f => f.Key == key, cancellationToken);

        if (flag == null)
        {
            throw new NotFoundException($"Feature flag with key '{key}' not found");
        }

        return MapToFlagResponse(flag);
    }

    /// <summary>
    /// Check if a feature is enabled
    /// </summary>
    public async Task<bool> IsFeatureEnabledAsync(string key, CancellationToken cancellationToken = default)
    {
        var flag = await _dbContext.FeatureFlags
            .FirstOrDefaultAsync(f => f.Key == key, cancellationToken);

        return flag?.IsEnabled ?? false;
    }

    /// <summary>
    /// Toggle a feature flag
    /// </summary>
    public async Task<FeatureFlagResponse> UpdateFeatureFlagAsync(
        string key,
        UpdateFeatureFlagRequest request,
        string userId,
        CancellationToken cancellationToken = default)
    {
        var flag = await _dbContext.FeatureFlags
            .FirstOrDefaultAsync(f => f.Key == key, cancellationToken);

        if (flag == null)
        {
            throw new NotFoundException($"Feature flag with key '{key}' not found");
        }

        flag.IsEnabled = request.IsEnabled;
        flag.UpdatedAt = DateTime.UtcNow;
        flag.UpdatedBy = userId;

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Feature flag {Key} {Status} by user {UserId}",
            key,
            request.IsEnabled ? "enabled" : "disabled",
            userId);

        // Reload with user info
        await _dbContext.Entry(flag).Reference(f => f.UpdatedByUser).LoadAsync(cancellationToken);

        return MapToFlagResponse(flag);
    }

    #endregion

    #region Helper Methods

    private static SiteSettingResponse MapToSettingResponse(SiteSetting setting)
    {
        return new SiteSettingResponse
        {
            Id = setting.Id,
            Key = setting.Key,
            Value = setting.IsSensitive ? "********" : setting.Value, // Mask sensitive values
            ValueType = setting.ValueType,
            Category = setting.Category,
            Description = setting.Description,
            IsPublic = setting.IsPublic,
            IsSensitive = setting.IsSensitive,
            UpdatedAt = setting.UpdatedAt,
            UpdatedBy = setting.UpdatedBy,
            UpdatedByName = setting.UpdatedByUser?.DisplayName ?? setting.UpdatedByUser?.Email
        };
    }

    private static FeatureFlagResponse MapToFlagResponse(FeatureFlag flag)
    {
        return new FeatureFlagResponse
        {
            Id = flag.Id,
            Key = flag.Key,
            IsEnabled = flag.IsEnabled,
            Name = flag.Name,
            Description = flag.Description,
            UpdatedAt = flag.UpdatedAt,
            UpdatedBy = flag.UpdatedBy,
            UpdatedByName = flag.UpdatedByUser?.DisplayName ?? flag.UpdatedByUser?.Email
        };
    }

    private static void ValidateSettingValue(string valueType, string value)
    {
        switch (valueType.ToLower())
        {
            case "int":
                if (!int.TryParse(value, out _))
                {
                    throw new ValidationException($"Value '{value}' is not a valid integer");
                }
                break;
            case "bool":
                if (!bool.TryParse(value, out _))
                {
                    throw new ValidationException($"Value '{value}' is not a valid boolean");
                }
                break;
            case "json":
                // Basic JSON validation - could be enhanced
                if (!value.TrimStart().StartsWith("{") && !value.TrimStart().StartsWith("["))
                {
                    throw new ValidationException($"Value must be valid JSON");
                }
                break;
            // "string" type accepts anything
        }
    }

    #endregion
}
