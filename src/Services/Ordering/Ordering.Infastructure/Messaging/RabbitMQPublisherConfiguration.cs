using System.Text.Json;
using Ordering.Application.EventHandlers.IntegrationEvents.Common;
using Ordering.Domain.Interface;
using Ordering.Domain.Entity;

namespace Ordering.Infastructure.Messaging;

public class RabbitMQPublisherConfiguration(IMessageOrder messageOrder) : IIntegrationEventPublisher
{
    public async Task PublishAsync<T>(T integrationEvent, CancellationToken cancellationToken) where T : class
    {

        var content = JsonSerializer.Serialize(integrationEvent);
        
        var exchange = "order-exchange";
        var routingkey = "order.confirmed";
        var messageBox = new OutboxMessage(
            type:typeof(T).FullName!,
            content: content,
            exchange: exchange,
            routingKey: routingkey,
            messageId: Guid.NewGuid().ToString()
        );
        await messageOrder.AddAsync(messageBox);

        messageBox.MarkAsProcessed();
    }
}
