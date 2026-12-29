using System.Text.Json;
using Ordering.Application.EventHandlers.IntegrationEvents.Common;
using RabbitMQ.Client;

namespace Ordering.Infastructure.Messaging;

public class RabbitMQPublisherConfiguration(IConnection connection) : IIntegrationEventPublisher
{
    public async Task PublishAsync<T>(T integrationEvent, CancellationToken cancellationToken) where T : class
    {
        await using var channel = await connection.CreateChannelAsync();
        var body = JsonSerializer.SerializeToUtf8Bytes(integrationEvent);
        await channel.ExchangeDeclareAsync(
            exchange: "order-exchange",
            type: ExchangeType.Topic,
            durable: true,
            autoDelete: false,
            cancellationToken: cancellationToken
        );
        await channel.BasicPublishAsync(
            exchange: "order-exchange",
            routingKey: "order.confirmed",
            mandatory: true,
            body: body,
            cancellationToken: cancellationToken
        );
    }
}
