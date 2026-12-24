using MediatR;
using Ordering.Application.EventHandlers.IntegrationEvents.Common;
using Ordering.Domain.Entity;
using Ordering.Domain.Event;

namespace Ordering.Application.EventHandlers.IntegrationEvents;

public class OrderConfirmedIntegrationEventHandler(IIntegrationEventPublisher publisher) : INotificationHandler<OrderConfirmedEvent>
{
    public async Task Handle(OrderConfirmedEvent notification, CancellationToken cancellationToken)
    {
        var integrationEvent = new OrderConfirmedIntegrationEvent(notification.OrderId, notification.CustomerId, notification.TotalPrice);
       await publisher.PublishAsync(integrationEvent,cancellationToken);
    }
}

