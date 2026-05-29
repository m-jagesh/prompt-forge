using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PromptVault.Domain.Common;
using PromptVault.Domain.Events;
using PromptVault.Infrastructure.EventHandlers;

namespace PromptVault.Infrastructure.Common;

/// <summary>
/// Dispatches domain events to registered handlers.
/// Uses a simple in-memory synchronous dispatch pattern.
/// </summary>
public class DomainEventDispatcher : IDomainEventDispatcher
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<DomainEventDispatcher> _logger;

    public DomainEventDispatcher(
        IServiceProvider serviceProvider,
        ILogger<DomainEventDispatcher> logger)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Dispatches a single domain event to all registered handlers.
    /// </summary>
    public async Task DispatchAsync(DomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        if (domainEvent == null)
        {
            throw new ArgumentNullException(nameof(domainEvent));
        }

        _logger.LogDebug(
            "Dispatching domain event {EventType} with ID {EventId}",
            domainEvent.GetType().Name,
            domainEvent.EventId);

        try
        {
            // Route events to their specific handlers
            // This is a simple implementation - could be extended with reflection or MediatR
            await RouteEventAsync(domainEvent, cancellationToken);

            _logger.LogDebug(
                "Successfully dispatched domain event {EventType}",
                domainEvent.GetType().Name);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error dispatching domain event {EventType}: {Message}",
                domainEvent.GetType().Name,
                ex.Message);

            // Don't rethrow - domain event dispatch failures should not break the main flow
        }
    }

    /// <summary>
    /// Dispatches multiple domain events sequentially.
    /// </summary>
    public async Task DispatchAsync(IEnumerable<DomainEvent> domainEvents, CancellationToken cancellationToken = default)
    {
        if (domainEvents == null)
        {
            throw new ArgumentNullException(nameof(domainEvents));
        }

        foreach (var domainEvent in domainEvents)
        {
            await DispatchAsync(domainEvent, cancellationToken);
        }
    }

    /// <summary>
    /// Routes a domain event to its specific handler(s).
    /// Add new event types and handlers here.
    /// </summary>
    private async Task RouteEventAsync(DomainEvent domainEvent, CancellationToken cancellationToken)
    {
        switch (domainEvent)
        {
            case UserRegisteredEvent userRegisteredEvent:
                await HandleUserRegisteredEventAsync(userRegisteredEvent, cancellationToken);
                break;

            case PasswordResetRequestedEvent passwordResetEvent:
                await HandlePasswordResetRequestedEventAsync(passwordResetEvent, cancellationToken);
                break;

            case CommentCreatedEvent commentEvent:
                await HandleCommentCreatedEventAsync(commentEvent, cancellationToken);
                break;

            case CommentDeletedEvent commentDeletedEvent:
                await HandleCommentDeletedEventAsync(commentDeletedEvent, cancellationToken);
                break;

            case PromptHiddenEvent promptHiddenEvent:
                await HandlePromptHiddenEventAsync(promptHiddenEvent, cancellationToken);
                break;

            case CommentHiddenEvent commentHiddenEvent:
                await HandleCommentHiddenEventAsync(commentHiddenEvent, cancellationToken);
                break;

            case CommentUnhiddenEvent commentUnhiddenEvent:
                await HandleCommentUnhiddenEventAsync(commentUnhiddenEvent, cancellationToken);
                break;

            // Add more event handlers here as needed

            default:
                _logger.LogWarning(
                    "No handler registered for domain event type {EventType}",
                    domainEvent.GetType().Name);
                break;
        }
    }

    /// <summary>
    /// Handles UserRegisteredEvent by invoking the UserRegisteredEventHandler.
    /// </summary>
    private async Task HandleUserRegisteredEventAsync(
        UserRegisteredEvent @event,
        CancellationToken cancellationToken)
    {
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var handler = scope.ServiceProvider.GetRequiredService<UserRegisteredEventHandler>();

            _logger.LogInformation(
                "Invoking UserRegisteredEventHandler for user {UserId}",
                @event.UserId);

            await handler.HandleAsync(@event, cancellationToken);

            _logger.LogInformation(
                "UserRegisteredEventHandler completed successfully for user {UserId}",
                @event.UserId);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error in UserRegisteredEventHandler for user {UserId}: {Message}",
                @event.UserId,
                ex.Message);
            throw; // Re-throw to be caught by RouteEventAsync
        }
    }

    /// <summary>
    /// Handles PasswordResetRequestedEvent by invoking the PasswordResetRequestedEventHandler.
    /// </summary>
    private async Task HandlePasswordResetRequestedEventAsync(
        PasswordResetRequestedEvent @event,
        CancellationToken cancellationToken)
    {
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var handler = scope.ServiceProvider.GetRequiredService<PasswordResetRequestedEventHandler>();

            _logger.LogInformation(
                "Invoking PasswordResetRequestedEventHandler for user {UserId}",
                @event.UserId);

            await handler.HandleAsync(@event, cancellationToken);

            _logger.LogInformation(
                "PasswordResetRequestedEventHandler completed successfully for user {UserId}",
                @event.UserId);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error in PasswordResetRequestedEventHandler for user {UserId}: {Message}",
                @event.UserId,
                ex.Message);
            throw;
        }
    }

    /// <summary>
    /// Handles CommentCreatedEvent by invoking the CommentCreatedEventHandler.
    /// </summary>
    private async Task HandleCommentCreatedEventAsync(
        CommentCreatedEvent @event,
        CancellationToken cancellationToken)
    {
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var handler = scope.ServiceProvider.GetRequiredService<CommentCreatedEventHandler>();

            _logger.LogInformation(
                "Invoking CommentCreatedEventHandler for comment {CommentId}",
                @event.CommentId);

            await handler.HandleAsync(@event, cancellationToken);

            _logger.LogInformation(
                "CommentCreatedEventHandler completed successfully for comment {CommentId}",
                @event.CommentId);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error in CommentCreatedEventHandler for comment {CommentId}: {Message}",
                @event.CommentId,
                ex.Message);
            throw;
        }
    }

    /// <summary>
    /// Handles CommentDeletedEvent by invoking the CommentDeletedEventHandler.
    /// </summary>
    private async Task HandleCommentDeletedEventAsync(
        CommentDeletedEvent @event,
        CancellationToken cancellationToken)
    {
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var handler = scope.ServiceProvider.GetRequiredService<CommentDeletedEventHandler>();

            _logger.LogInformation(
                "Invoking CommentDeletedEventHandler for comment {CommentId}",
                @event.CommentId);

            await handler.HandleAsync(@event, cancellationToken);

            _logger.LogInformation(
                "CommentDeletedEventHandler completed successfully for comment {CommentId}",
                @event.CommentId);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error in CommentDeletedEventHandler for comment {CommentId}: {Message}",
                @event.CommentId,
                ex.Message);
            throw;
        }
    }

    /// <summary>
    /// Handles PromptHiddenEvent by invoking the ContentHiddenEventHandler.
    /// </summary>
    private async Task HandlePromptHiddenEventAsync(
        PromptHiddenEvent @event,
        CancellationToken cancellationToken)
    {
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var handler = scope.ServiceProvider.GetRequiredService<ContentHiddenEventHandler>();

            _logger.LogInformation(
                "Invoking ContentHiddenEventHandler for prompt {PromptId}",
                @event.PromptId);

            await handler.HandlePromptHiddenAsync(@event, cancellationToken);

            _logger.LogInformation(
                "ContentHiddenEventHandler completed successfully for prompt {PromptId}",
                @event.PromptId);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error in ContentHiddenEventHandler for prompt {PromptId}: {Message}",
                @event.PromptId,
                ex.Message);
            throw;
        }
    }

    /// <summary>
    /// Handles CommentHiddenEvent by invoking the ContentHiddenEventHandler and CommentHiddenEventHandler.
    /// </summary>
    private async Task HandleCommentHiddenEventAsync(
        CommentHiddenEvent @event,
        CancellationToken cancellationToken)
    {
        try
        {
            using var scope = _serviceProvider.CreateScope();

            // Handle content moderation notification
            var contentHandler = scope.ServiceProvider.GetRequiredService<ContentHiddenEventHandler>();
            _logger.LogInformation(
                "Invoking ContentHiddenEventHandler for comment {CommentId}",
                @event.CommentId);
            await contentHandler.HandleCommentHiddenAsync(@event, cancellationToken);

            // Handle comment count decrement
            var countHandler = scope.ServiceProvider.GetRequiredService<CommentHiddenEventHandler>();
            _logger.LogInformation(
                "Invoking CommentHiddenEventHandler for comment {CommentId}",
                @event.CommentId);
            await countHandler.HandleAsync(@event, cancellationToken);

            _logger.LogInformation(
                "CommentHiddenEvent handlers completed successfully for comment {CommentId}",
                @event.CommentId);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error in CommentHiddenEvent handlers for comment {CommentId}: {Message}",
                @event.CommentId,
                ex.Message);
            throw;
        }
    }

    /// <summary>
    /// Handles CommentUnhiddenEvent by invoking the CommentUnhiddenEventHandler.
    /// </summary>
    private async Task HandleCommentUnhiddenEventAsync(
        CommentUnhiddenEvent @event,
        CancellationToken cancellationToken)
    {
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var handler = scope.ServiceProvider.GetRequiredService<CommentUnhiddenEventHandler>();

            _logger.LogInformation(
                "Invoking CommentUnhiddenEventHandler for comment {CommentId}",
                @event.CommentId);

            await handler.HandleAsync(@event, cancellationToken);

            _logger.LogInformation(
                "CommentUnhiddenEventHandler completed successfully for comment {CommentId}",
                @event.CommentId);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error in CommentUnhiddenEventHandler for comment {CommentId}: {Message}",
                @event.CommentId,
                ex.Message);
            throw;
        }
    }
}
