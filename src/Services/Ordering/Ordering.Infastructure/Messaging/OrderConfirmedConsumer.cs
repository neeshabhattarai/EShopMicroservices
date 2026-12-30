using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Ordering.Application.EventHandlers.IntegrationEvents;
using Ordering.Domain.Entity;
using Ordering.Domain.Event;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Channels;
using Ordering.Domain.Interface;

namespace Ordering.Infastructure.Messaging;

public class OrderConfirmedConsumer(IConnection connection,ILogger<OrderConfirmedConsumer> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var channelOptions = new CreateChannelOptions(
        publisherConfirmationsEnabled: true,
        publisherConfirmationTrackingEnabled:true
        );
        await using var channel = await connection.CreateChannelAsync(channelOptions,stoppingToken);
        var consumer = new AsyncEventingBasicConsumer(channel);
        var dictionary = new Dictionary<string, object?>
        {
            ["x-dead-letter-exchange"] = "order-dlx",
            ["x-dead-letter-routing-key"] = "order.failed"
        }; 
        var retryExchange=new Dictionary<string, object?>
        {
            ["x-message-ttl"]=5000,
            ["x-dead-letter-exchange"] = "order-exchange",
            ["x-dead-letter-routing-key"] = "order.confirmed"
        };
        //Defining dlx
        await channel.ExchangeDeclareAsync(
            exchange: "order-dlx",
            type: ExchangeType.Direct,
            durable: true,
            autoDelete: false,
            cancellationToken: stoppingToken
        );
        //Defining queue
        await channel.QueueDeclareAsync(
            queue: "order-failed-queue",
            durable: true,
            autoDelete: false,
            cancellationToken: stoppingToken
        );
        //Binding queue
        await channel.QueueBindAsync(
            queue: "order-failed-queue",
            exchange: "order-dlx",
            routingKey: "order.failed",
            cancellationToken: stoppingToken
        );
        //Defining order exchange
        await channel.ExchangeDeclareAsync(
            exchange: "order-exchange",
            type: ExchangeType.Topic,
            durable: true,
            autoDelete: false,
            cancellationToken: stoppingToken
        );
        //Defining order confirmed queue
        await channel.QueueDeclareAsync(
        queue: "order-confirmed-queue",
        durable: true,
        autoDelete: false,
        arguments: dictionary,
        cancellationToken: stoppingToken
    );
        await channel.QueueBindAsync(
            queue: "order-confirmed-queue",
            exchange: "order-exchange",
            routingKey: "order.confirmed",
            cancellationToken: stoppingToken
        );
        await channel.ExchangeDeclareAsync(
            exchange: "order-retry-exchange",
            type: ExchangeType.Direct,
            durable: true,
            autoDelete: false,
            cancellationToken: stoppingToken
        );
        await channel.QueueDeclareAsync(
            queue: "order-retry-queue",
            durable: true,
            autoDelete: false,
            arguments:retryExchange,
            cancellationToken: stoppingToken
        );
        await channel.QueueBindAsync(
            queue: "order-retry-queue",
            exchange: "order-retry-exchange",
            routingKey: "order.retry",
            cancellationToken: stoppingToken
        );
            var channelLock = new SemaphoreSlim(1, 1);
        consumer.ReceivedAsync += async (sender, eventArgs) =>
        {

            try
            {
                var body = eventArgs.Body.ToArray();
                var desiliarizeBody = JsonSerializer.Deserialize<OrderConfirmedIntegrationEvent>(body);
                if (desiliarizeBody is null)
                {
                    throw new InvalidDataException("Invalid integration data");
                }
                if (desiliarizeBody.customerId == Guid.Empty || desiliarizeBody.orderId  == Guid.Empty)
                {
                    throw new InvalidDataException("Invalid order data");
                }
               await channelLock.WaitAsync(stoppingToken);
            try
                {
                    await channel.BasicAckAsync(
                        deliveryTag: eventArgs.DeliveryTag,
                        multiple: false,
                        cancellationToken: stoppingToken
                      );

                    }
                    finally
                    {
                         channelLock.Release();
                    } 
            }catch(JsonException jsonException)
            {
                await channelLock.WaitAsync(stoppingToken);
                logger.LogError(jsonException, jsonException.Message);
                try
                {
                    
                await channel.BasicNackAsync(
                    deliveryTag: eventArgs.DeliveryTag,
                    multiple: false,
                    requeue: false,
                    stoppingToken
                );
                }
                finally
                {
                    channelLock.Release(); 
                }
            }catch(InvalidDataException dataException)
            {
                logger.LogError(dataException, dataException.Message);
                await channelLock.WaitAsync(stoppingToken);
                try
                {
                    await channel.BasicNackAsync(
                     deliveryTag: eventArgs.DeliveryTag,
                     multiple: false,
                     requeue: false
                    );
                }
                finally
                {
                    channelLock.Release();
                }
            }
            catch (Exception ex)
            {
                    await channelLock.WaitAsync(stoppingToken);
                try
                {

                logger.LogError(ex,"Failed to process message :{MessageId}",eventArgs.BasicProperties.MessageId);
                var headers = eventArgs.BasicProperties.Headers;
                var retryCount=0;
                if (headers != null && headers.TryGetValue("retry-count", out var value))

                {
                    retryCount=Convert.ToInt16(value);
                }
                retryCount++;
                var updateHeaders = headers == null ? new Dictionary<string, object?>() : new Dictionary<string, object?>(headers);
                updateHeaders["retry-count"]=retryCount;
                var basicProperties = new BasicProperties

                {
                    MessageId = eventArgs.BasicProperties.MessageId,
                    CorrelationId = eventArgs.BasicProperties.CorrelationId,
                    ContentType = eventArgs.BasicProperties.ContentType,
                    DeliveryMode=eventArgs.BasicProperties.DeliveryMode,
                    Headers = updateHeaders
                };
                if(retryCount>3){
                    await channel.BasicPublishAsync(
                    exchange: "order-dlx",
                    routingKey: "order.failed",
                    mandatory: true,
                    body: eventArgs.Body,
                    basicProperties: basicProperties,
                    cancellationToken:stoppingToken
                );
                }else{  
                await channel.BasicPublishAsync(
                    exchange: "order-retry-exchange",
                    routingKey: "order.retry",
                    mandatory:true,
                    body: eventArgs.Body,
                    basicProperties:basicProperties,
                    cancellationToken: stoppingToken
                );
                }
                await channel.BasicAckAsync(
                    deliveryTag: eventArgs.DeliveryTag,
                    multiple: false,
                    cancellationToken: stoppingToken
                );  
            }
            finally
            {
                channelLock.Release();
                }
            }

        };
        await channel.BasicQosAsync(
            0,
            10,
            false,
            stoppingToken
        );

        await channel.BasicConsumeAsync(
         queue: "order-confirmed-queue",
         autoAck: false,
         consumer: consumer,
         cancellationToken: stoppingToken
        );
        await Task.Delay(
            Timeout.Infinite,
            stoppingToken
        );

    }
}