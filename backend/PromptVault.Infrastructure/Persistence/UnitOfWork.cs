using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PromptVault.Domain.Common;
using PromptVault.Domain.Events;
using PromptVault.Domain.Repositories;
using PromptVault.Infrastructure.EventHandlers;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Infrastructure.Persistence;

/// <summary>
/// Unit of Work implementation for coordinating database transactions.
/// Publishes domain events after successful save.
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly PromptVaultDbContext _context;
    private readonly IDomainEventDispatcher _eventDispatcher;
    private readonly PromptViewEventHandler _promptViewEventHandler;
    private readonly ILogger<UnitOfWork> _logger;

    public UnitOfWork(
        PromptVaultDbContext context,
        IDomainEventDispatcher eventDispatcher,
        PromptViewEventHandler promptViewEventHandler,
        ILogger<UnitOfWork> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _eventDispatcher = eventDispatcher ?? throw new ArgumentNullException(nameof(eventDispatcher));
        _promptViewEventHandler = promptViewEventHandler ?? throw new ArgumentNullException(nameof(promptViewEventHandler));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Collect domain events before saving
        var domainEvents = _context.ChangeTracker.Entries<IAggregateRoot>()
            .Where(e => e.Entity.DomainEvents.Any())
            .SelectMany(e => e.Entity.DomainEvents)
            .ToList();

        _logger.LogDebug(
            "SaveChangesAsync: Saving changes to database. DomainEvents={EventCount}",
            domainEvents.Count);

        var result = await _context.SaveChangesAsync(cancellationToken);

        _logger.LogDebug(
            "SaveChangesAsync: Saved {ChangeCount} changes to database",
            result);

        // Publish domain events after successful save
        if (result > 0 && domainEvents.Any())
        {
            _logger.LogDebug(
                "Processing {EventCount} domain events",
                domainEvents.Count);

            foreach (var domainEvent in domainEvents)
            {
                // Use centralized event dispatcher for all events
                await _eventDispatcher.DispatchAsync(domainEvent, cancellationToken);

                // Also dispatch to legacy handlers for backward compatibility
                await DispatchLegacyEventAsync(domainEvent, cancellationToken);
            }

            // Clear domain events after dispatching
            foreach (var entry in _context.ChangeTracker.Entries<IAggregateRoot>())
            {
                entry.Entity.ClearDomainEvents();
            }

            // Save changes made by event handlers
            var eventHandlerChanges = await _context.SaveChangesAsync(cancellationToken);

            _logger.LogDebug(
                "SaveChangesAsync: Saved {ChangeCount} changes from event handlers",
                eventHandlerChanges);
        }
        else
        {
            // Clear domain events even if no changes
            foreach (var entry in _context.ChangeTracker.Entries<IAggregateRoot>())
            {
                entry.Entity.ClearDomainEvents();
            }
        }

        return result;
    }

    /// <summary>
    /// Dispatches events to legacy handlers for backward compatibility.
    /// These handlers update denormalized data in the Prompts table.
    /// </summary>
    private async Task DispatchLegacyEventAsync(DomainEvent domainEvent, CancellationToken cancellationToken)
    {
        switch (domainEvent)
        {
            case PromptViewedEvent promptViewed:
                await _promptViewEventHandler.HandlePromptViewedAsync(promptViewed, cancellationToken);
                break;
                // Other events are handled by IDomainEventDispatcher
        }
    }

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_context.Database.CurrentTransaction == null)
        {
            await _context.Database.BeginTransactionAsync(cancellationToken);
        }
    }

    public async Task CommitAsync(CancellationToken cancellationToken = default)
    {
        if (_context.Database.CurrentTransaction != null)
        {
            await _context.Database.CurrentTransaction.CommitAsync(cancellationToken);
        }
    }

    public async Task RollbackAsync(CancellationToken cancellationToken = default)
    {
        if (_context.Database.CurrentTransaction != null)
        {
            await _context.Database.CurrentTransaction.RollbackAsync(cancellationToken);
        }
    }

    public void Dispose()
    {
        _context.Database.CurrentTransaction?.Dispose();
        _context.Dispose();
    }
}
