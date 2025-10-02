namespace API.Application.SeedWork.Events;

// Runs around the actual event handler (pre/post work) and MUST call/await `next()` to continue the pipeline.
public interface IDomainEventHandlerBehavior<TEvent>
{
    Task HandleAsync(TEvent @event, DomainEventHandlerDelegate next, CancellationToken ct);
}

public delegate Task DomainEventHandlerDelegate();