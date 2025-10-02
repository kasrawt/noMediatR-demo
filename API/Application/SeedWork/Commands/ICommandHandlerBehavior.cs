namespace API.Application.SeedWork.Commands;

public delegate Task<TResult> CommandHandlerDelegate<TResult>();

public delegate Task CommandHandlerDelegate();

// Behavior that wraps a command handler producing a result (pre/post work around `next()`).
public interface ICommandHandlerBehavior<TCommand, TResult>
{
    Task<TResult> HandleAsync(TCommand command, CommandHandlerDelegate<TResult> next, CancellationToken ct);
}

// Behavior that wraps a command handler with no result.
public interface ICommandHandlerBehavior<TCommand>
{
    Task HandleAsync(TCommand command, CommandHandlerDelegate next, CancellationToken ct);
}