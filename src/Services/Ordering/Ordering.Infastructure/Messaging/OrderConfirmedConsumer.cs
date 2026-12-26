using System.Text.Json;
using Microsoft.Extensions.Hosting;
using Ordering.Application.EventHandlers.IntegrationEvents;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Collections.Generic;

namespace Ordering.Infastructure.Messaging;

public class OrderConfirmedConsumer(IConnection connection):BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var dictionary = new Dictionary<string, object?>
        {
            ["x-dead-letter-exchange"] = "order-dlx",
            ["x-dead-letter-routing-key"] = "order.failed",

        };
        await using var channel = await connection.CreateChannelAsync();
        var consumer = new AsyncEventingBasicConsumer(channel);
        await channel.ExchangeDeclareAsync(
         exchange: "order-confirmed",
         type: ExchangeType.Topic,
         durable: true,
         autoDelete: false
        );
        
        await channel.QueueDeclareAsync(
        queue: "order-confirmed-queue",
        durable: true,
        exclusive: false,
        autoDelete: false,
        arguments:dictionary
        );
        await channel.QueueBindAsync(
         queue: "order-confirmed-queue",
         exchange: "order-event",
         routingKey: "order.confirmed"
        );
        await channel.ExchangeDeclareAsync(
         exchange: "order-dlx",
         type: ExchangeType.Direct,
         durable: true,
         autoDelete: false
        );
        await channel.QueueDeclareAsync(
        queue: "order-dead-letter-queue",
        durable: true,
        exclusive: false,
        autoDelete: false
        );
        await channel.QueueBindAsync(
         queue: "order-dead-letter-queue",
         exchange: "order-dlx",
         routingKey: "order.failed"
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
                 requeue: false
                );
            }
        };

            await channel.BasicConsumeAsync(
                queue: "order-confirmed-queue",
                autoAck: false,
                consumer: consumer
                );
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
}
