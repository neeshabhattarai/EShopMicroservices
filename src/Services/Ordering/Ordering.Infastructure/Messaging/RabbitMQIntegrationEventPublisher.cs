using System.Text.Json;
using Ordering.Application.EventHandlers.IntegrationEvents.Common;
using RabbitMQ.Client;

namespace Ordering.Infastructure.Messaging;

public class RabbitMQIntegrationEventPublisher : IIntegrationEventPublisher
{
    private readonly IConnection connection;
    public RabbitMQIntegrationEventPublisher(IConnection _connection)
    {
        connection = _connection;
    }
    public static async Task<RabbitMQIntegrationEventPublisher> CreateAsync()
    {
        var factory = new ConnectionFactory
        {
            HostName = "localhost",
            Port = 5672,
            UserName = "guest",
            Password = "guest"
        };
        var connection = await factory.CreateConnectionAsync();
        return new RabbitMQIntegrationEventPublisher(connection);
    }

    public async Task PublishAsync<T>(T integrationEvent, CancellationToken cancellationToken = default) where T : class
    {
        await using var channel = await connection.CreateChannelAsync();
        var body = JsonSerializer.SerializeToUtf8Bytes(integrationEvent);
        var properties = new BasicProperties
        {
            DeliveryMode = DeliveryModes.Persistent
        };
        await channel.ExchangeDeclareAsync(
         exchange: "order-event",
         type: ExchangeType.Topic,
         autoDelete: false,
         durable: true,
         cancellationToken:cancellationToken
        );
        await channel.BasicPublishAsync(
        exchange: "order-event",
        routingKey: "order.confirmed",
        mandatory: true,
        basicProperties: properties,
        body: body,
        cancellationToken: cancellationToken
        );
    }
}
