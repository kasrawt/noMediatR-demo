namespace API.Application.SeedWork;

public interface IEntityBase
{
    // Returns a SNAPSHOT of currently raised domain events and clears the internal buffer
    // so they are not published twice. Callers should treat returned events as immutable.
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

    // Raise a domain event from within your aggregate's behavior.
    // IMPORTANT:
    //  - Events should be simple data (POCOs) describing *what happened*.
    //  - No services or external I/O here; handlers will react later.
    //  - Nulls are rejected to keep event streams clean.
    protected void AddDomainEvent(object @event)
    {
        ArgumentNullException.ThrowIfNull(@event, nameof(@event));

        _events ??= new();
        _events.Enqueue(@event);
    }
}

