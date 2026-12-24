using MediatR;
using Ordering.Domain.Event;

namespace Ordering.Application.EventHandlers;

public class OrderConfirmedEventHandler : INotificationHandler<OrderConfirmedEvent>
{
    public Task Handle(OrderConfirmedEvent notification, CancellationToken cancellationToken)
    {
      Console.WriteLine($"Order Confirme {notification.OrderId}");
      return  Task.CompletedTask;
    }
}
