using API.Application.Models.Users.Events;
using API.Application.SeedWork;

namespace API.Application.Models.Users;

public sealed class User : EntityBase
{
    public static User RegisterUserByMail(Guid id, string name, string email)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(email);

        var user = new User(id, name, email, null);
        user.AddDomainEvent(new UserRegisteredByMailDomainEvent(id, name, email));

        return user;
    }

    public static User RegisterUserByPhone(Guid id, string name, string phone)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(phone);

        return new(id, name, null, phone);
    }

    private User(Guid id, string name, string? email, string? phone)
    {
        Id = id;
        Name = name;
        Email = email;
        Phone = phone;
    }

    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string? Email { get; private set; }
    public string? Phone { get; private set; }
}