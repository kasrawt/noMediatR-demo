namespace API.Application.SeedWork.Commands;

public interface ICommandHandler<TCommand>
    where TCommand : notnull, ICommand
{
    Task HandleAsync(TCommand command, CancellationToken ct);
}

public interface ICommandHandler<TCommand, TResult>
    where TCommand : notnull, ICommand<TResult>
{
    Task<TResult> HandleAsync(TCommand command, CancellationToken ct);
}