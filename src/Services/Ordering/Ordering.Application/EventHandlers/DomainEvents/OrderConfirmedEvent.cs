using MediatR;
using Ordering.Domain.Event;

namespace Ordering.Application.EventHandlers.DomainEvents;

public class OrderConfirmedEventHandler : INotificationHandler<OrderConfirmedEvent>
{
    public Task Handle(OrderConfirmedEvent notification, CancellationToken cancellationToken)
    {
      Console.WriteLine($"Order Confirmed {notification.OrderId}");
      return  Task.CompletedTask;
    }
}
