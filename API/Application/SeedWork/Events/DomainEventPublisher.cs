using System.Collections.Concurrent;
using System.Linq.Expressions;

namespace API.Application.SeedWork.Events;

public interface IDomainEventPublisher
{
    // Publishes a single domain event through the behavior/handler pipeline.
    Task PublishAsync<TEvent>(TEvent @event, CancellationToken ct);
}

public class DomainEventPublisher : IDomainEventPublisher
{
    // Cache wrapper instances per *runtime* event type to avoid repeated reflection.
    private static readonly ConcurrentDictionary<Type, IDomainEventHandlerWrapper> _cache = new();

    // Resolve behaviors/handlers from DI at publish time.
    private readonly IServiceProvider _serviceProvider;

    public DomainEventPublisher(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
    }

    public async Task PublishAsync<TEvent>(TEvent @event, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(@event, nameof(@event));

        // Find or build a wrapper for the concrete event type (handles open generics).
        var wrapper = _cache.GetOrAdd(@event.GetType(), static eventType =>
        {
            // Construct DomainEventHandlerWrapper<eventType> dynamically
            var wrapperType = typeof(DomainEventHandlerWrapper<>).MakeGenericType(eventType);

            // Compile a tiny factory to avoid Activator.CreateInstance in hot paths.
            var ctor = wrapperType.GetConstructor(Type.EmptyTypes)!;
            var factory = Expression.Lambda<Func<IDomainEventHandlerWrapper>>(Expression.New(ctor)).Compile();
            return factory();
        });

        // Run the event through behaviors + the concrete handler resolved from DI.
        await wrapper.HandleAsync(@event, _serviceProvider, ct);
    }
}
