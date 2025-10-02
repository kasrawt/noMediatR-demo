namespace API.Application.SeedWork.Commands;

public delegate Task<TResult> CommandHandlerDelegate<TResult>();

public delegate Task CommandHandlerDelegate();

public interface ICommandHandlerBehavior<TCommand, TResult>
{
    Task<TResult> HandleAsync(TCommand command, CommandHandlerDelegate<TResult> next, CancellationToken ct);
}

public interface ICommandHandlerBehavior<TCommand>
{
    Task HandleAsync(TCommand command, CommandHandlerDelegate next, CancellationToken ct);
}