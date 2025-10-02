namespace API.Application.SeedWork.Events;

public interface IDomainEventHandlerBehavior<TEvent>
{
    Task HandleAsync(TEvent @event, DomainEventHandlerDelegate next, CancellationToken ct);
}

public delegate Task DomainEventHandlerDelegate();