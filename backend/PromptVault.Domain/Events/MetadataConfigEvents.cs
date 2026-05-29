using PromptVault.Domain.Common;

namespace PromptVault.Domain.Events;

/// <summary>
/// Base record for all metadata configuration-related domain events.
/// </summary>
public abstract record MetadataConfigDomainEvent : DomainEvent
{
    /// <summary>
    /// Gets the ID of the metadata configuration item that raised the event.
    /// </summary>
    public Guid ConfigId { get; }

    /// <summary>
    /// Gets the type of metadata configuration (PromptType, AiModel, ProgrammingLanguage).
    /// </summary>
    public string ConfigType { get; }

    protected MetadataConfigDomainEvent(Guid configId, string configType)
    {
        ConfigId = configId;
        ConfigType = configType ?? throw new ArgumentNullException(nameof(configType));
    }
}

/// <summary>
/// Raised when a new metadata configuration item is created.
/// </summary>
public sealed record MetadataConfigCreatedEvent : MetadataConfigDomainEvent
{
    /// <summary>
    /// Gets the name of the created metadata configuration.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets the display name of the created metadata configuration.
    /// </summary>
    public string DisplayName { get; }

    /// <summary>
    /// Gets the user ID of the admin who created this configuration.
    /// </summary>
    public string CreatedByUserId { get; }

    public MetadataConfigCreatedEvent(
        Guid configId,
        string configType,
        string name,
        string displayName,
        string createdByUserId)
        : base(configId, configType)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        DisplayName = displayName ?? throw new ArgumentNullException(nameof(displayName));
        CreatedByUserId = createdByUserId ?? throw new ArgumentNullException(nameof(createdByUserId));
    }
}

/// <summary>
/// Raised when a metadata configuration item is updated.
/// </summary>
public sealed record MetadataConfigUpdatedEvent : MetadataConfigDomainEvent
{
    /// <summary>
    /// Gets the name of the metadata configuration.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets the new display name (if changed).
    /// </summary>
    public string? NewDisplayName { get; }

    /// <summary>
    /// Gets the new sort order (if changed).
    /// </summary>
    public int? NewSortOrder { get; }

    /// <summary>
    /// Gets the user ID of the admin who updated this configuration.
    /// </summary>
    public string UpdatedByUserId { get; }

    public MetadataConfigUpdatedEvent(
        Guid configId,
        string configType,
        string name,
        string? newDisplayName,
        int? newSortOrder,
        string updatedByUserId)
        : base(configId, configType)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        NewDisplayName = newDisplayName;
        NewSortOrder = newSortOrder;
        UpdatedByUserId = updatedByUserId ?? throw new ArgumentNullException(nameof(updatedByUserId));
    }
}

/// <summary>
/// Raised when a metadata configuration item is deactivated (soft deleted).
/// </summary>
public sealed record MetadataConfigDeactivatedEvent : MetadataConfigDomainEvent
{
    /// <summary>
    /// Gets the name of the deactivated metadata configuration.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets the user ID of the admin who deactivated this configuration.
    /// </summary>
    public string DeactivatedByUserId { get; }

    /// <summary>
    /// Gets the usage count at the time of deactivation.
    /// </summary>
    public int UsageCount { get; }

    public MetadataConfigDeactivatedEvent(
        Guid configId,
        string configType,
        string name,
        string deactivatedByUserId,
        int usageCount)
        : base(configId, configType)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        DeactivatedByUserId = deactivatedByUserId ?? throw new ArgumentNullException(nameof(deactivatedByUserId));
        UsageCount = usageCount;
    }
}

/// <summary>
/// Raised when metadata configuration items are reordered.
/// </summary>
public sealed record MetadataConfigReorderedEvent : DomainEvent
{
    /// <summary>
    /// Gets the type of metadata configuration being reordered.
    /// </summary>
    public string ConfigType { get; }

    /// <summary>
    /// Gets the IDs in their new order.
    /// </summary>
    public List<Guid> NewOrder { get; }

    /// <summary>
    /// Gets the user ID of the admin who performed the reordering.
    /// </summary>
    public string ReorderedByUserId { get; }

    public MetadataConfigReorderedEvent(
        string configType,
        List<Guid> newOrder,
        string reorderedByUserId)
    {
        ConfigType = configType ?? throw new ArgumentNullException(nameof(configType));
        NewOrder = newOrder ?? throw new ArgumentNullException(nameof(newOrder));
        ReorderedByUserId = reorderedByUserId ?? throw new ArgumentNullException(nameof(reorderedByUserId));
    }
}
