using System.Text.Json;
using Ordering.Application.EventHandlers.IntegrationEvents.Common;
using RabbitMQ.Client;

namespace Ordering.Infastructure.Messaging;

public class RabbitMQIntegrationEventPublisher (IConnection connection): IIntegrationEventPublisher
{
    public async Task PublishAsync<T>(T integrationEvent, CancellationToken cancellationToken = default) where T : class
    {
        await using var channel = await connection.CreateChannelAsync();
        await channel.ExchangeDeclareAsync(
         exchange: "order-confirmed",
         type: ExchangeType.Topic,
         durable: true,
         autoDelete: false,
         cancellationToken: cancellationToken
         );
        var body = JsonSerializer.SerializeToUtf8Bytes(integrationEvent);
        var basicProperties = new BasicProperties
        {
            DeliveryMode = DeliveryModes.Persistent
        };
        await channel.BasicPublishAsync(
         exchange: "order-confirmed",
         routingKey: "order.congirmed",
         mandatory:true,
         basicProperties: basicProperties,
         body: body,
         cancellationToken: cancellationToken
        );
    }
}
