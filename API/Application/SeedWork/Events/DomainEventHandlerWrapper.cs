namespace API.Application.SeedWork.Events;

// Internal wrapper to adapt a concrete IDomainEventHandler<TEvent> to a non-generic call site.
interface IDomainEventHandlerWrapper
{
    Task HandleAsync(object @event, IServiceProvider sp, CancellationToken ct);
}

sealed class DomainEventHandlerWrapper<TEvent> : IDomainEventHandlerWrapper
{
    public async Task HandleAsync(object @event, IServiceProvider sp, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(@event);

        // Resolves the concrete handler from DI and passes the cast event.
        async Task handle() => await sp
            .GetRequiredService<IDomainEventHandler<TEvent>>()
            .HandleAsync((TEvent)@event, ct)
            .ConfigureAwait(false);

        // Build the behavior pipeline around the terminal handler:
        // - Get behaviors from DI
        // - Reverse to make first-registered run outermost (common middleware pattern)
        // - Aggregate to compose: behavior(..., next) → () => behavior.HandleAsync(event, next, ct)
        await sp
            .GetServices<IDomainEventHandlerBehavior<TEvent>>()
            .Reverse()
            .Aggregate(
                (DomainEventHandlerDelegate)handle,
                (next, behavior) => () => behavior.HandleAsync((TEvent)@event, next, ct)
            )();
    }
}
