using API.Application.Models.Users;

namespace API.Contracts.Users;

public class UserDto
{
    public static UserDto From(User user)
    {
        ArgumentNullException.ThrowIfNull(user);
        return new(user.Id, user.Name, user.Email, user.Phone);
    }

    private UserDto(Guid id, string name, string? email, string? phone)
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