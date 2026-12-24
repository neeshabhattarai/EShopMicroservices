using Ordering.Domain.Interface;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Ordering.Domain.Event;

public record OrderCreatedEvent(Guid CustomerId, Guid OrderId, decimal TotalPrice) : IDomainEvent
{
    public DateTime OccuredOn { get; } = DateTime.UtcNow;
};
public record OrderCancelledEvent(Guid OrderId) : IDomainEvent
{
    public DateTime OccuredOn { get; } = DateTime.UtcNow;
}
public record OrderConfirmedEvent(Guid OrderId,Guid CustomerId,decimal TotalPrice) : IDomainEvent
{
    public DateTime OccuredOn { get; } = DateTime.UtcNow;
}
