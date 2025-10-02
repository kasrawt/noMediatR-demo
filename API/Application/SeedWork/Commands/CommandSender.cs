using System.Collections.Concurrent;
using System.Linq.Expressions;

namespace API.Application.SeedWork.Commands;

public interface ICommandSender
{
    Task SendAsync<TCommand>(TCommand command, CancellationToken ct)
        where TCommand : notnull, ICommand;

    Task<TResult> SendAsync<TResult>(ICommand<TResult> command, CancellationToken ct);
}

public sealed class CommandSender : ICommandSender
{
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

        async Task handle()
        {
            await _serviceProvider.GetRequiredService<ICommandHandler<TCommand>>()
                .HandleAsync(command, ct)
                .ConfigureAwait(false);
        }

        await _serviceProvider
            .GetServices<ICommandHandlerBehavior<TCommand>>()
            .Reverse()
            .Aggregate((CommandHandlerDelegate)handle, (next, behavior) => () => behavior.HandleAsync(command, next, ct))();
    }

    public Task<TResult> SendAsync<TResult>(ICommand<TResult> command, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(command, nameof(command));

        var wrapper = _cache.GetOrAdd(command.GetType(), static cmdType =>
            {
                var wrapperType = typeof(CommandHandlerWrapper<,>).MakeGenericType(cmdType, typeof(TResult));
                var constructor = wrapperType.GetConstructor(Type.EmptyTypes)!;
                var factory = Expression.Lambda<Func<ICommandHandlerWrapper>>(Expression.New(constructor)).Compile();
                return factory();
            }
        );

        return ((ICommandHandlerWrapper<TResult>)wrapper)
            .HandleAsync(command, _serviceProvider, ct);
    }
}
