using Microsoft.Extensions.DependencyInjection;
using Ordering.Domain.Entity;
using Ordering.Domain.Interface;
using Ordering.Infastructure.Repository;
namespace Ordering.Infastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfastructure(this IServiceCollection service)
    {
        service.AddScoped<IOrderRepository, OrderRepository>();
        return service;
    }
}
