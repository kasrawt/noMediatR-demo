# 🚀 Lightweight CQRS & Event Infrastructure in .NET

This project provides a **minimal CQRS-style command and event handling system** without requiring external libraries like **MediatR**.  
It offers:
- **Command handling** with behaviors (pipelines, logging, validation, etc.).  
- **Domain event publishing** with handler pipelines.  
- **Caching & reflection** internally for performance.  

---

## 📦 Features
- ✅ **Commands**
  - `ICommand` / `ICommand<TResult>`
  - Handlers: `ICommandHandler<TCommand>` and `ICommandHandler<TCommand, TResult>`
  - Behaviors (middleware):  
    - `ICommandHandlerBehavior<TCommand>`  
    - `ICommandHandlerBehavior<TCommand, TResult>`  
  - Sending via `ICommandSender`  

- ✅ **Domain Events**
  - Handlers: `IDomainEventHandler<TEvent>`
  - Behaviors (middleware): `IDomainEventHandlerBehavior<TEvent>`  
  - Publishing via `IDomainEventPublisher`  

- ✅ **Pipeline behaviors**
  - Similar to ASP.NET Core middleware — you can inject logging, validation, metrics, etc.  

---

## 🛠 How it Works

### Commands
A command is a request that changes state:  

```csharp
public record RegisterUserByMailCommand(Guid Id, string Name, string Email) : ICommand<User>;
```

The handler processes the command:  

```csharp
public class RegisterUserByMailHandler 
    : ICommandHandler<RegisterUserByMailCommand, User>
{
    public Task<User> HandleAsync(RegisterUserByMailCommand command, CancellationToken ct)
    {
        // Your logic: persist user, send email, etc.
    }
}
```

Send the command through the **CommandSender**:  

```csharp
var addedUser = await commandSender.SendAsync(
    new RegisterUserByMailCommand(Guid.NewGuid(), "Alice", "alice@example.com"),
    ct);
```

### Command Behaviors
Behaviors let you wrap command execution (logging, validation, retries, etc.):  

```csharp
public class LoggingBehavior<TCommand, TResult> 
    : ICommandHandlerBehavior<TCommand, TResult>
{
    private readonly ILogger<LoggingBehavior<TCommand, TResult>> _logger;

    public async Task<TResult> HandleAsync(
        TCommand command,
        CommandHandlerDelegate<TResult> next,
        CancellationToken ct)
    {
        _logger.LogInformation("Handling {Command}", typeof(TCommand).Name);

        var result = await next();

        _logger.LogInformation("Handled {Command}", typeof(TCommand).Name);

        return result;
    }
}
```

---

### Domain Events
Events represent something that happened:  

```csharp
public record UserRegistered(Guid Id, string Email);
```

Handler:  

```csharp
public class SendWelcomeEmailHandler 
    : IDomainEventHandler<UserRegistered>
{
    public Task HandleAsync(UserRegistered @event, CancellationToken ct)
    {
        // Send email
    }
}
```

Publisher:  

```csharp
await domainEventPublisher.PublishAsync(new UserRegistered(user.Id, user.Email), ct);
```

### Event Behaviors
Add cross-cutting concerns to events:  

```csharp
public class EventLoggingBehavior<TEvent> 
    : IDomainEventHandlerBehavior<TEvent>
{
    private readonly ILogger<EventLoggingBehavior<TEvent>> _logger;

    public async Task HandleAsync(
        TEvent @event,
        DomainEventHandlerDelegate next,
        CancellationToken ct)
    {
        _logger.LogInformation("Publishing event {Event}", typeof(TEvent).Name);
        await next();
    }
}
```

---

## ⚙️ Dependency Injection Setup
Register handlers and behaviors in your DI container (ASP.NET Core example):  

```csharp
services.AddScoped<ICommandSender, CommandSender>();
services.AddScoped<IDomainEventPublisher, DomainEventPublisher>();

services.Scan(scan => scan
    .FromAssembliesOf(typeof(ICommandHandler<>), typeof(IDomainEventHandler<>))
    .AddClasses()
    .AsImplementedInterfaces()
    .WithScopedLifetime());
```

---

## 🎯 Why Not MediatR?
- You don’t always need the **full MediatR package** for simple CQRS/Event handling.  
- This implementation is **minimal**, **type-safe**, and **open for extension**.  
- Fits projects where MediatR would be “too heavy”.  
- You only need to add it to your **Application layer**, not the **Domain layer** — which I prefer, since the Domain layer should focus solely on business logic.  
