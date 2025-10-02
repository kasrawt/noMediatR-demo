using API.Application.SeedWork.Events;

namespace API.Application.DomainEventBehaviors;

// Simple pipeline behavior that logs before and after the event handler runs.
// MUST call/await `next()` to continue the pipeline.
public class LoggingBehavior<TEvent> : IDomainEventHandlerBehavior<TEvent>
{
    private readonly ILogger<LoggingBehavior<TEvent>> _logger;

    public LoggingBehavior(ILogger<LoggingBehavior<TEvent>> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task HandleAsync(TEvent @event, DomainEventHandlerDelegate next, CancellationToken ct)
    {
        var eventName = typeof(TEvent).Name;
        _logger.LogInformation("Handling domain event {EventName} with data: {@Event}", eventName, @event);

        try
        {
            // IMPORTANT: invoke the rest of the pipeline + actual handler
            await next().ConfigureAwait(false);

            _logger.LogInformation("Domain event {EventName} handled successfully", eventName);
        }
        catch (Exception ex)
        {
            // Log and rethrow so the transaction can roll back if needed
            _logger.LogError(ex, "Domain event {EventName} failed: {@Event}", eventName, @event);
            throw;
        }
    }
}
