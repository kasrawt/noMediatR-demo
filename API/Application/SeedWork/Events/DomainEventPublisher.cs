using System.Collections.Concurrent;
using System.Linq.Expressions;

namespace API.Application.SeedWork.Events;

public interface IDomainEventPublisher
{
    Task PublishAsync<TEvent>(TEvent @event, CancellationToken ct);
}

public class DomainEventPublisher : IDomainEventPublisher
{
    private static readonly ConcurrentDictionary<Type, IDomainEventHandlerWrapper> _cache = new();
    private readonly IServiceProvider _serviceProvider;

    public DomainEventPublisher(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
    }

    public async Task PublishAsync<TEvent>(TEvent @event, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(@event, nameof(@event));

        var wrapper = _cache.GetOrAdd(@event.GetType(), static cmdType =>
        {
            var wrapperType = typeof(DomainEventHandlerWrapper<>).MakeGenericType(cmdType);
            var constructor = wrapperType.GetConstructor(Type.EmptyTypes)!;
            var factory = Expression.Lambda<Func<IDomainEventHandlerWrapper>>(Expression.New(constructor)).Compile();
            return factory();
        });

        await wrapper.HandleAsync(@event, _serviceProvider, ct);
    }
}
