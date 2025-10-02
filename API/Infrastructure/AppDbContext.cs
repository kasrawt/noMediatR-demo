using API.Application.Models.Users;
using API.Application.SeedWork;
using API.Application.SeedWork.Events;
using Microsoft.EntityFrameworkCore;

namespace API.Infrastructure;

public class AppDbContext(DbContextOptions<AppDbContext> options, IDomainEventPublisher eventPublisher)
    : DbContext(options)
{
    private readonly IDomainEventPublisher _eventPublisher = eventPublisher;

    public DbSet<User> Users => Set<User>();

    public async Task CommitChangesAsync(CancellationToken ct = default)
    {
        // We publish domain events here so handlers can enqueue work inside the same transaction.
        // IMPORTANT:
        //  - Handlers MUST NOT perform external I/O (email/API/message bus) directly.
        //  - Instead they should persist integration events OR "deferred commands" into an Outbox table
        //  - Then SaveChangesAsync below commits BOTH entity changes AND Outbox rows atomically.
        //  - A background worker will later read the Outbox and execute external side effects with retries/idempotency.
        //  - If the transaction rolls back, neither domain changes nor Outbox rows are committed → no side effects leak.
        await PublishEventsAsync(ct);

        await base.SaveChangesAsync(ct).ConfigureAwait(false);
    }

    private async Task PublishEventsAsync(CancellationToken ct)
    {
        // Gather all domain events from tracked entities that implement IEntityBase.
        // ReadAndClearEvents() returns events and clears them, 
        // so they are only published once.
        var events = ChangeTracker
            .Entries<IEntityBase>()
            .SelectMany(e => e.Entity.ReadAndClearEvents())
            .ToArray();

        // If no domain events are found, nothing to do.
        if (events.Length == 0)
            return;

        // Publish each event sequentially.
        // After each publish, recursively check if new events
        // were raised as side-effects and publish those too.
        foreach (var @event in events)
        {
            await _eventPublisher.PublishAsync(@event, ct).ConfigureAwait(false);

            // Recursive call ensures that cascading domain events
            // (events triggered by handling another event) are also published.
            await PublishEventsAsync(ct);
        }
    }
}
