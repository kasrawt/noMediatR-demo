using API.Application.SeedWork.Commands;
using API.Application.SeedWork.Events;

namespace API.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.Scan(scan => scan
            .FromEntryAssembly()
            .AddClasses(cls => cls.AssignableTo(typeof(ICommandHandler<>)))
            .AsImplementedInterfaces()
            .WithTransientLifetime()
        );

        services.Scan(scan => scan
            .FromEntryAssembly()
            .AddClasses(cls => cls.AssignableTo(typeof(ICommandHandler<,>)))
            .AsImplementedInterfaces()
            .WithTransientLifetime()
        );

        services.Scan(scan => scan
            .FromEntryAssembly()
            .AddClasses(cls => cls.AssignableTo(typeof(ICommandHandlerBehavior<>)))
            .AsImplementedInterfaces()
            .WithTransientLifetime()
        );

        services.Scan(scan => scan
            .FromEntryAssembly()
            .AddClasses(cls => cls.AssignableTo(typeof(ICommandHandlerBehavior<,>)))
            .AsImplementedInterfaces()
            .WithTransientLifetime()
        );

        services.Scan(scan => scan
            .FromEntryAssembly()
            .AddClasses(cls => cls.AssignableTo(typeof(IDomainEventHandler<>)))
            .AsImplementedInterfaces()
            .WithTransientLifetime()
        );

        services.Scan(scan => scan
            .FromEntryAssembly()
            .AddClasses(cls => cls.AssignableTo(typeof(IDomainEventHandlerBehavior<>)))
            .AsImplementedInterfaces()
            .WithTransientLifetime()
        );

        services.AddTransient<ICommandSender, CommandSender>();
        services.AddTransient<IDomainEventPublisher, DomainEventPublisher>();

        return services;
    }
}