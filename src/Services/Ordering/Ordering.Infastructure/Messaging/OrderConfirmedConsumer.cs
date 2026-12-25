using System.Text.Json;
using Ordering.Application.EventHandlers.IntegrationEvents;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Ordering.Infastructure.Messaging;

public class OrderConfirmedConsumer(IConnection connection)
{
    public async Task StartConsumingAsync()
    {
        await using var channel = await connection.CreateChannelAsync();
        var consumer = new AsyncEventingBasicConsumer(channel);
        await channel.ExchangeDeclareAsync(
         exchange: "order-event",
         type: ExchangeType.Topic,
         durable: true,
         autoDelete: false
        );
        await channel.QueueDeclareAsync(
        queue: "order-confirmed-queue",
        durable: true,
        exclusive: false,
        autoDelete: false
        );
        await channel.QueueBindAsync(
         queue: "order-confirmed-queue",
         exchange: "order-event",
         routingKey: "order.confirmed"
        );
        consumer.ReceivedAsync += async (sender, eventArgs) =>
        {
            try
            {
                var body = eventArgs.Body.ToArray();
                var message = JsonSerializer.Deserialize<OrderConfirmedIntegrationEvent>(body);
                if (message is null)
                    throw new InvalidOperationException("Invalid message");

                Console.WriteLine($"Order confirmed: {message.orderId}");

                await channel.BasicAckAsync(
                deliveryTag: eventArgs.DeliveryTag,
                multiple: false
                );
            }
            catch (Exception)
            {
                await channel.BasicNackAsync(
                 deliveryTag: eventArgs.DeliveryTag,
                 multiple: false,
                 requeue: true
                );
            }
        };
        await channel.BasicConsumeAsync(
                   queue: "order-confirmed-queue",
                   autoAck: false,
                   consumer: consumer
               );
    }
}
