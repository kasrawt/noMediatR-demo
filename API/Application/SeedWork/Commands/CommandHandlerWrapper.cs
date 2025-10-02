namespace API.Application.SeedWork.Commands;

// Marker for non-generic access
interface ICommandHandlerWrapper { }

interface ICommandHandlerWrapper<TResult> : ICommandHandlerWrapper
{
    Task<TResult> HandleAsync(ICommand<TResult> command, IServiceProvider sp, CancellationToken ct);
}

sealed class CommandHandlerWrapper<TCommand, TResult> : ICommandHandlerWrapper<TResult>
    where TCommand : notnull, ICommand<TResult>
{
    public async Task<TResult> HandleAsync(ICommand<TResult> command, IServiceProvider sp, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(command);

        // Terminal handler: resolve concrete handler from DI and invoke it
        async Task<TResult> handle() => await sp
            .GetRequiredService<ICommandHandler<TCommand, TResult>>()
            .HandleAsync((TCommand)command, ct)
            .ConfigureAwait(false);

        // Compose behaviors around the terminal handler:
        //  - Get all registered behaviors
        //  - Reverse to make first-registered run outermost (middleware pattern)
        //  - Aggregate to chain: behavior(..., next) → () => behavior.HandleAsync(command, next, ct)
        return await sp
            .GetServices<ICommandHandlerBehavior<TCommand, TResult>>()
            .Reverse()
            .Aggregate(
                (CommandHandlerDelegate<TResult>)handle,
                (next, behavior) => () => behavior.HandleAsync((TCommand)command, next, ct)
            )();
    }
}
