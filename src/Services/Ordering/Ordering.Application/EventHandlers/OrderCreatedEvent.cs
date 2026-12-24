using MediatR;
using Ordering.Domain.Event;

namespace Ordering.Application.EventHandlers;

public class OrderCreatedEventHandler : INotificationHandler<OrderCreatedEvent>
{
    public Task Handle(OrderCreatedEvent notification, CancellationToken cancellationToken)
    {
                Console.WriteLine(
            $"Order created: {notification.OrderId}");

        return Task.CompletedTask;

    }
}
