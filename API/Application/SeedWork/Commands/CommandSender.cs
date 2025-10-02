using System.Collections.Concurrent;
using System.Linq.Expressions;

namespace API.Application.SeedWork.Commands;

public interface ICommandSender
{
    // Fire-and-forget command (no result)
    Task SendAsync<TCommand>(TCommand command, CancellationToken ct)
        where TCommand : notnull, ICommand;

    // Command that returns a result
    Task<TResult> SendAsync<TResult>(ICommand<TResult> command, CancellationToken ct);
}

public sealed class CommandSender : ICommandSender
{
    // Cache handler WRAPPERS by concrete command type (for TResult-commands) to avoid repeated reflection.
    private static readonly ConcurrentDictionary<Type, ICommandHandlerWrapper> _cache = new();

    private readonly IServiceProvider _serviceProvider;

    public CommandSender(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
    }

    public async Task SendAsync<TCommand>(TCommand command, CancellationToken ct)
        where TCommand : notnull, ICommand
    {
        ArgumentNullException.ThrowIfNull(command);

        // Terminal handler: the actual ICommandHandler<TCommand>
        async Task handle()
        {
            await _serviceProvider.GetRequiredService<ICommandHandler<TCommand>>()
                .HandleAsync(command, ct)
                .ConfigureAwait(false);
        }

        // Compose behaviors around the terminal handler:
        // - Reverse(): first-registered behavior becomes outermost (middleware pattern)
        // - Aggregate(): thread the 'next' delegate through the chain
        await _serviceProvider
            .GetServices<ICommandHandlerBehavior<TCommand>>()
            .Reverse()
            .Aggregate(
                (CommandHandlerDelegate)handle,
                (next, behavior) => () => behavior.HandleAsync(command, next, ct)
            )();
    }

    public Task<TResult> SendAsync<TResult>(ICommand<TResult> command, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(command, nameof(command));

        // Find or build a wrapper specialized to the concrete command type + TResult
        var wrapper = _cache.GetOrAdd(command.GetType(), static cmdType =>
        {
            // Build CommandHandlerWrapper<cmdType, TResult> at runtime
            var wrapperType = typeof(CommandHandlerWrapper<,>).MakeGenericType(cmdType, typeof(TResult));

            // Compile a tiny factory once (faster than Activator)
            var constructor = wrapperType.GetConstructor(Type.EmptyTypes)!;
            var factory = Expression
                .Lambda<Func<ICommandHandlerWrapper>>(Expression.New(constructor))
                .Compile();

            return factory();
        }
        );

        // Invoke the composed pipeline (behaviors + concrete handler) through the wrapper
        return ((ICommandHandlerWrapper<TResult>)wrapper)
            .HandleAsync(command, _serviceProvider, ct);
    }
}
