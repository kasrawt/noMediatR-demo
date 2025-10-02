using API.Application.SeedWork.Commands;

public class LoggingBehavior<TCommand, TResult> : ICommandHandlerBehavior<TCommand, TResult>
{
    private readonly ILogger<LoggingBehavior<TCommand, TResult>> _logger;

    public LoggingBehavior(ILogger<LoggingBehavior<TCommand, TResult>> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<TResult> HandleAsync(TCommand command, CommandHandlerDelegate<TResult> next, CancellationToken ct)
    {
        var commandName = typeof(TCommand).Name;
        _logger.LogInformation("Handling command {CommandName} with data: {@Command}", commandName, command);

        try
        {
            // MUST call/await next() to reach the handler
            var result = await next().ConfigureAwait(false);

            _logger.LogInformation("Command {CommandName} handled successfully with result: {@Result}", commandName, result);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Command {CommandName} failed: {@Command}", commandName, command);
            throw;
        }
        // NOTE: avoid logging secrets/PII in {Command}/{Result} if commands contain sensitive data.
    }
}

public class LoggingBehavior<TCommand> : ICommandHandlerBehavior<TCommand>
{
    private readonly ILogger<LoggingBehavior<TCommand>> _logger;

    public LoggingBehavior(ILogger<LoggingBehavior<TCommand>> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task HandleAsync(TCommand command, CommandHandlerDelegate next, CancellationToken ct)
    {
        var commandName = typeof(TCommand).Name;
        _logger.LogInformation("Handling command {CommandName} with data: {@Command}", commandName, command);

        try
        {
            // MUST call/await to continue the pipeline
            await next().ConfigureAwait(false);

            _logger.LogInformation("Command {CommandName} handled successfully", commandName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Command {CommandName} failed: {@Command}", commandName, command);
            throw;
        }
    }
}
