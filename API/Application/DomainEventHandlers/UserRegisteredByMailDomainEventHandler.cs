using API.Application.Models.Users.Events;
using API.Application.SeedWork.Events;

namespace API.Application.DomainEventHandlers;

public class UserRegisteredByMailDomainEventHandler : IDomainEventHandler<UserRegisteredByMailDomainEvent>
{
    public Task HandleAsync(UserRegisteredByMailDomainEvent @event, CancellationToken ct)
    {
        // Handle the event (e.g., send a welcome email)
        // or create and publush an integration event

        return Task.CompletedTask;
    }
}