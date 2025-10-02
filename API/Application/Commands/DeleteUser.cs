using API.Application.SeedWork.Commands;
using API.Infrastructure;

namespace API.Application.Commands;

public record DeleteUserCommand(Guid Id) : ICommand;

public class DeleteUserCommandHandler(AppDbContext dbContext) : ICommandHandler<DeleteUserCommand>
{
    public async Task HandleAsync(DeleteUserCommand command, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(command);

        var existingUser = await dbContext.Users.FindAsync(command.Id, ct).ConfigureAwait(false);
        if (existingUser is { })
        {
            dbContext.Remove(existingUser);
            await dbContext.CommitChangesAsync(ct).ConfigureAwait(false);
        }
    }
}