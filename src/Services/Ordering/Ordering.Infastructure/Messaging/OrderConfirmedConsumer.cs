
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Ordering.Application.Abstraction;
using Ordering.Application.EventHandlers.IntegrationEvents;
using Ordering.Domain.Entity;
using Ordering.Domain.Interface;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Ordering.Infastructure.Messaging;

public class OrderConfirmedConsumer(
    IConnection connection,
    ILogger<OrderConfirmedConsumer> logger,
    IServiceScopeFactory serviceScopeFactory)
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
                channelOptions,
                stoppingToken);
        var consumer = new AsyncEventingBasicConsumer(channel);

        // Dead-letter queue configuration
        var deadLetterArguments = new Dictionary<string, object?>
        {
            ["x-dead-letter-exchange"] = "order-dlx",
            ["x-dead-letter-routing-key"] = "order.failed"
        };

        // Retry queue configuration
        var retryArguments = new Dictionary<string, object?>
        {
            ["x-message-ttl"] = 5000,
            ["x-dead-letter-exchange"] = "order-exchange",
            ["x-dead-letter-routing-key"] = "order.confirmed"
        };

        // Declare DLX
        await channel.ExchangeDeclareAsync(
            exchange: "order-dlx",
            type: ExchangeType.Direct,
            durable: true,
            autoDelete: false,
            cancellationToken: stoppingToken);

        // Declare failed queue
        await channel.QueueDeclareAsync(
            queue: "order-failed-queue",
            durable: true,
            autoDelete: false,
            cancellationToken: stoppingToken);

        await channel.QueueBindAsync(
            queue: "order-failed-queue",
            exchange: "order-dlx",
            routingKey: "order.failed",
            cancellationToken: stoppingToken);

        // Declare main exchange
        await channel.ExchangeDeclareAsync(
            exchange: "order-exchange",
            type: ExchangeType.Topic,
            durable: true,
            autoDelete: false,
            cancellationToken: stoppingToken);

        // Declare main queue
        await channel.QueueDeclareAsync(
            queue: "order-confirmed-queue",
            durable: true,
            autoDelete: false,
            arguments: deadLetterArguments,
            cancellationToken: stoppingToken);

        await channel.QueueBindAsync(
            queue: "order-confirmed-queue",
            exchange: "order-exchange",
            routingKey: "order.confirmed",
            cancellationToken: stoppingToken);

        // Declare retry exchange
        await channel.ExchangeDeclareAsync(
            exchange: "order-retry-exchange",
            type: ExchangeType.Direct,
            durable: true,
            autoDelete: false,
            cancellationToken: stoppingToken);

        // Declare retry queue
        await channel.QueueDeclareAsync(
            queue: "order-retry-queue",
            durable: true,
            autoDelete: false,
            arguments: retryArguments,
            cancellationToken: stoppingToken);

        await channel.QueueBindAsync(
            queue: "order-retry-queue",
            exchange: "order-retry-exchange",
            routingKey: "order.retry",
            cancellationToken: stoppingToken);

        // InMemory learning setup:
        // Serialize message processing inside this consumer instance.
        using var channelLock = new SemaphoreSlim(1, 1);

        consumer.ReceivedAsync += async (sender, eventArgs) =>
        {
            await channelLock.WaitAsync(stoppingToken);

            try
            {
                try
                {
                    // 1. Validate MessageId
                    var messageId = eventArgs.BasicProperties.MessageId;

                    if (string.IsNullOrWhiteSpace(messageId))
                    {
                        throw new InvalidDataException(
                            "MessageId is missing.");
                    }

                    // 2. Deserialize message
                    var body = eventArgs.Body.ToArray();

                    var integrationEvent =
                        JsonSerializer.Deserialize<OrderConfirmedIntegrationEvent>(
                            body);

                    if (integrationEvent is null)
                    {
                        throw new InvalidDataException(
                            "Invalid integration event.");
                    }

                    if (integrationEvent.customerId == Guid.Empty ||
                        integrationEvent.orderId == Guid.Empty)
                    {
                        throw new InvalidDataException(
                            "Invalid order data.");
                    }

                    // 3. Create a scope for scoped services
                    using var scope = serviceScopeFactory.CreateScope();

                    var messageRepository =
                        scope.ServiceProvider
                            .GetRequiredService<IProcessedMessageRepository>();

                    var unitOfWork =
                        scope.ServiceProvider
                            .GetRequiredService<IUnitOfWork>();

                    // 4. Check whether message was already processed
                    var alreadyProcessed =
                        await messageRepository.ExistsAsync(
                            messageId,
                            stoppingToken);

                    if (alreadyProcessed)
                    {
                        logger.LogInformation(
                            "Duplicate message received: {MessageId}",
                            messageId);

                        // Already processed. Skip business logic.
                        await channel.BasicAckAsync(
                            eventArgs.DeliveryTag,
                            false,
                            stoppingToken);

                        return;
                    }

                    // 5. Perform actual business operation here.
                    //
                    // IMPORTANT:
                    // Resolve your application service/repository from
                    // this same scope and perform the business operation.
                    //
                    // Example:
                    // await orderService.HandleOrderConfirmedAsync(
                    //     integrationEvent,
                    //     stoppingToken);

                    // 6. Add Inbox record
                    var processedMessage =
                        new ProcessedMessage(messageId);

                    await messageRepository.AddAsync(
                        processedMessage,
                        stoppingToken);

                    // 7. Save changes
                    // Business changes and ProcessedMessage should be
                    // tracked by the same scoped DbContext.
                    await unitOfWork.SaveChangesAsync(stoppingToken);

                    // 8. ACK only after SaveChanges succeeds
                    await channel.BasicAckAsync(
                        eventArgs.DeliveryTag,
                        false,
                        stoppingToken);

                    logger.LogInformation(
                        "Message processed successfully: {MessageId}",
                        messageId);
                }
                catch (JsonException ex)
                {
                    logger.LogError(
                        ex,
                        "Invalid JSON message.");

                    // Malformed JSON should go directly to DLQ.
                    await channel.BasicNackAsync(
                        eventArgs.DeliveryTag,
                        false,
                        false,
                        stoppingToken);
                }
                catch (InvalidDataException ex)
                {
                    logger.LogError(
                        ex,
                        "Invalid message received.");

                    // Invalid data should go directly to DLQ.
                    await channel.BasicNackAsync(
                        eventArgs.DeliveryTag,
                        false,
                        false,
                        stoppingToken);
                }
                catch (Exception ex)
                {
                    logger.LogError(
                        ex,
                        "Failed to process message: {MessageId}",
                        eventArgs.BasicProperties.MessageId);

                    // Retry handling
                    var headers = eventArgs.BasicProperties.Headers;

                    var retryCount = 0;

                    if (headers != null &&
                        headers.TryGetValue("retry-count", out var value))
                    {
                        try
                        {
                            retryCount = Convert.ToInt32(value);
                        }
                        catch
                        {
                            retryCount = 0;
                        }
                    }

                    retryCount++;

                    var updatedHeaders =
                        headers == null
                            ? new Dictionary<string, object?>()
                            : new Dictionary<string, object?>(headers);

                    updatedHeaders["retry-count"] = retryCount;

                    var properties = new BasicProperties
                    {
                        MessageId = eventArgs.BasicProperties.MessageId,
                        CorrelationId = eventArgs.BasicProperties.CorrelationId,
                        ContentType = eventArgs.BasicProperties.ContentType,
                        DeliveryMode = DeliveryModes.Persistent,
                        Headers = updatedHeaders
                    };

                    if (retryCount > 3)
                    {
                        logger.LogWarning(
                            ex,
                            "Maximum retries reached. Sending to DLQ: {MessageId}",
                            properties.MessageId);

                        await channel.BasicPublishAsync(
                            exchange: "order-dlx",
                            routingKey: "order.failed",
                            mandatory: true,
                            body: eventArgs.Body,
                            basicProperties: properties,
                            cancellationToken: stoppingToken);
                    }
                    else
                    {
                        logger.LogWarning(
                            ex,         
                             "Unable to parse retry-count header. Using default value 0.");

                        await channel.BasicPublishAsync(
                            exchange: "order-retry-exchange",
                            routingKey: "order.retry",
                            mandatory: true,
                            body: eventArgs.Body,
                            basicProperties: properties,
                            cancellationToken: stoppingToken);
                    }

                    // ACK original only after republishing succeeds.
                    await channel.BasicAckAsync(
                        eventArgs.DeliveryTag,
                        false,
                        stoppingToken);
                }
            }
            finally
            {
                channelLock.Release();
            }
        };

        await channel.BasicQosAsync(
            0,
            10,
            false,
            stoppingToken);

        await channel.BasicConsumeAsync(
            queue: "order-confirmed-queue",
            autoAck: false,
            consumer: consumer,
            cancellationToken: stoppingToken);

        await Task.Delay(
            Timeout.Infinite,
            stoppingToken);
    }
}
