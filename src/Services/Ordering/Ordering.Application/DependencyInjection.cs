using Microsoft.Extensions.DependencyInjection;
using BuildingBlocks;
using BuildingBlocks.Behaviour;
using BuildingBlocks.Logging;

namespace Ordering.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection service)
    {
        service.AddMediatR(c =>
        {
            c.RegisterServicesFromAssemblies();
            c.AddOpenBehavior(typeof(ValidatorBehaviour<,>));
            c.AddOpenBehavior(typeof(LoggerGlobal<,>));
        });
        return service;
    }
}
