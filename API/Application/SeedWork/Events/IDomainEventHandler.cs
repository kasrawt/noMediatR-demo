namespace API.Application.SeedWork.Events;

public interface IDomainEventHandler<TEvent>
{
    Task HandleAsync(TEvent @event, CancellationToken ct);
}