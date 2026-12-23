using MediatR;
using Ordering.Domain.Entity;
using Ordering.Domain.Event;
namespace Ordering.Application.EventHandlers;

public class OrderCancelledEventHandlers : INotificationHandler<OrderCancelledEvent>
{
    public Task Handle(OrderCancelledEvent notification, CancellationToken cancellationToken)
    {
        Console.WriteLine($"Order {notification.OrderId} is cancelled");
        return Task.CompletedTask;
    }
}
