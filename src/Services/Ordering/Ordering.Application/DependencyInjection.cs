using Microsoft.Extensions.DependencyInjection;
using BuildingBlocks;
using BuildingBlocks.Behaviour;
using BuildingBlocks.Logging;
using Microsoft.AspNetCore.Components;
using Ordering.Application.EventHandlers.DomainEvents;

namespace Ordering.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection service)
    {
        service.AddMediatR(c =>
        {
            c.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);
            c.AddOpenBehavior(typeof(ValidatorBehaviour<,>));
            c.AddOpenBehavior(typeof(LoggerGlobal<,>));
        });
        service.AddScoped<DomainEventDispatcher>();
        return service;
    }
}
