
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Ordering.Domain.Interface;
using RabbitMQ.Client;

namespace Ordering.Infastructure.Messaging;

public class OutboxBackgroundPublisher(
    IConnection connection,
    IServiceScopeFactory scopeFactory,
    ILogger<OutboxBackgroundPublisher> logger)
    : BackgroundService
{
    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        var channelOptions = new CreateChannelOptions(
            publisherConfirmationsEnabled: true,
            publisherConfirmationTrackingEnabled: true
        );

        await using var channel =
            await connection.CreateChannelAsync(
                channelOptions, stoppingToken);

        await channel.ExchangeDeclareAsync(
            exchange: "order-exchange",
            type: ExchangeType.Topic,
            durable: true,
            autoDelete: false,
            cancellationToken: stoppingToken
        );

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = scopeFactory.CreateScope();

                var messageOrder =
                    scope.ServiceProvider.GetRequiredService<IMessageOrder>();

                var messages =
                    await messageOrder.GetPendingMessageAsync(stoppingToken);

                foreach (var message in messages)
                {
                    try
                    {
                        var body = Encoding.UTF8.GetBytes(message.Content);

                        var properties = new BasicProperties
                        {
                            MessageId = message.MessageId,
                            ContentType = "application/json",
                            Persistent = true
                        };

                        await channel.BasicPublishAsync(
                            exchange: message.Exchange,
                            routingKey: message.RoutingKey,
                            mandatory: true,
                            basicProperties: properties,
                            body: body,
                            cancellationToken: stoppingToken
                        );

                        message.MarkAsProcessed();

                        await messageOrder.SaveChangesAsync(stoppingToken);

                        logger.LogInformation(
                            "Outbox message {MessageId} published",
                            message.MessageId);
                    }
                    catch (OperationCanceledException)
                        when (stoppingToken.IsCancellationRequested)
                    {
                        throw;
                    }
                    catch (Exception ex)
                    {
                        message.MarkAsFailed(ex.Message);

                        await messageOrder.SaveChangesAsync(stoppingToken);

                        logger.LogError(
                            ex,
                            "Failed to publish outbox message {MessageId}",
                            message.MessageId);
                    }
                }
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Outbox publisher iteration failed");
            }

            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }
    }
}
