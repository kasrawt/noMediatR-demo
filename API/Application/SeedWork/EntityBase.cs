namespace API.Application.SeedWork;

public interface IEntityBase
{
    object[] ReadAndClearEvents();
}

public abstract class EntityBase : IEntityBase
{
    private Queue<object>? _events;

    public object[] ReadAndClearEvents()
    {
        if (_events is not { Count: > 0 })
            return [];

        var events = _events.ToArray();

        _events.Clear();

        return events;
    }

    protected void AddDomainEvent(object @event)
    {
        ArgumentNullException.ThrowIfNull(@event, nameof(@event));

        _events ??= new();
        _events.Enqueue(@event);
    }
}
