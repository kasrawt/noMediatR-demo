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
        await PublishEventsAsync(ct);
        await base.SaveChangesAsync(ct).ConfigureAwait(false);
    }

    private async Task PublishEventsAsync(CancellationToken ct)
    {
        var events = ChangeTracker
        .Entries<IEntityBase>()
        .SelectMany(e => e.Entity.ReadAndClearEvents())
        .ToArray();

        if (events.Length == 0)
            return;

        foreach (var @event in events)
        {
            await _eventPublisher.PublishAsync(@event, ct).ConfigureAwait(false);
            await PublishEventsAsync(ct);
        }
    }
}