namespace API.Application.Models.Users.Events;

public record UserRegisteredByMailDomainEvent(Guid Id, string Name, string Email);
