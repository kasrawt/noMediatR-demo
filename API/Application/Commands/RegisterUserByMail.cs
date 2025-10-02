using API.Application.Models.Users;
using API.Application.SeedWork.Commands;
using API.Infrastructure;

namespace API.Application.Commands;

// Command that *creates* a user and returns the created entity.
public record RegisterUserByMailCommand(Guid Id, string Name, string Email) : ICommand<User>;

public class RegisterUserByMailCommandHandler(AppDbContext dbContext) : ICommandHandler<RegisterUserByMailCommand, User>
{
    public async Task<User> HandleAsync(RegisterUserByMailCommand command, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(command);

        var addingUser = User.RegisterUserByMail(command.Id, command.Name, command.Email);

        dbContext.Users.Add(addingUser);
        await dbContext.CommitChangesAsync(ct).ConfigureAwait(false);

        return addingUser;
    }
}