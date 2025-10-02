namespace API.Application.SeedWork.Commands;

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

        async Task<TResult> handle() => await sp
            .GetRequiredService<ICommandHandler<TCommand, TResult>>()
            .HandleAsync((TCommand)command, ct)
            .ConfigureAwait(false);

        return await sp
            .GetServices<ICommandHandlerBehavior<TCommand, TResult>>()
            .Reverse()
            .Aggregate((CommandHandlerDelegate<TResult>)handle, (next, behavior) => () => behavior.HandleAsync((TCommand)command, next, ct))();
    }
}