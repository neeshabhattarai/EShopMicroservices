using Microsoft.Extensions.DependencyInjection;
using Ordering.Application.Abstraction;
using Ordering.Application.EventHandlers.IntegrationEvents.Common;
using Ordering.Domain.Entity;
using Ordering.Domain.Interface;
using Ordering.Infastructure.Messaging;
using Ordering.Infastructure.Repository;
using RabbitMQ.Client;
using MediatR;
using System.Diagnostics;
namespace Ordering.Infastructure;

public static class DependencyInjection
{
    public static  IServiceCollection AddInfastructure(this IServiceCollection service)
    {
        service.AddScoped<IOrderRepository, OrderRepository>();
        service.AddScoped<IProcessedMessageRepository, ProcessedMessageRepository>();
        service.AddSingleton<IIntegrationEventPublisher, RabbitMQPublisherConfiguration>();
        service.AddScoped<IUnitOfWork, UnitOfWork>();
        return service;
    }
}
