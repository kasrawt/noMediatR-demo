namespace API.Application.SeedWork.Events;

interface IDomainEventHandlerWrapper
{
    Task HandleAsync(object @event, IServiceProvider sp, CancellationToken ct);
}

sealed class DomainEventHandlerWrapper<TEvent> : IDomainEventHandlerWrapper
{
    public async Task HandleAsync(object @event, IServiceProvider sp, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(@event);

        async Task handle() => await sp
            .GetRequiredService<IDomainEventHandler<TEvent>>()
            .HandleAsync((TEvent)@event, ct)
            .ConfigureAwait(false);

        await sp
            .GetServices<IDomainEventHandlerBehavior<TEvent>>()
            .Reverse()
            .Aggregate((DomainEventHandlerDelegate)handle, (next, behavior) => () => behavior.HandleAsync((TEvent)@event, next, ct))();
    }
}