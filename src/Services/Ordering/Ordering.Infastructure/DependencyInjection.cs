using Microsoft.Extensions.DependencyInjection;
using Ordering.Application.EventHandlers.IntegrationEvents.Common;
using Ordering.Domain.Entity;
using Ordering.Domain.Interface;
using Ordering.Infastructure.Messaging;
using Ordering.Infastructure.Repository;
using RabbitMQ.Client;
namespace Ordering.Infastructure;

public static class DependencyInjection
{
    public static  IServiceCollection AddInfastructure(this IServiceCollection service)
    {
        service.AddScoped<IOrderRepository, OrderRepository>();
        service.AddSingleton<IIntegrationEventPublisher, RabbitMQIntegrationEventPublisher>();
        return service;
    }
}
