using API.Application.Commands;
using API.Application.Extensions;
using API.Application.SeedWork.Commands;
using API.Contracts.Users;
using API.Infrastructure;
using API.Infrastructure.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();

var connectionString = builder.Configuration.GetConnectionString("Default");
builder.Services.AddDatabase(connectionString!);
builder.Services.AddSingleton<DatabaseMigrator>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

await app.Services.GetRequiredService<DatabaseMigrator>().MigrateAsync();

app.MapPost("/api/users", async ([FromServices] ICommandSender commandSender,
                                 [FromBody] RegisterUserByMailRequest request,
                                 CancellationToken ct) =>
{
    if (request is null)
        return Results.BadRequest("User cannot be null.");

    var command = new RegisterUserByMailCommand(
        Id: Guid.NewGuid(),
        Name: request.Name,
        Email: request.Email);

    var addedUser = await commandSender.SendAsync(command, ct);

    return Results.Created($"/api/users/{addedUser.Id}", UserDto.From(addedUser));
});

app.MapDelete("/api/users", async ([FromServices] ICommandSender commandSender,
                                   Guid userId,
                                   CancellationToken ct) =>
{
    var command = new DeleteUserCommand(userId);

    await commandSender.SendAsync(command, ct);

    return Results.NoContent();
});

app.Run();