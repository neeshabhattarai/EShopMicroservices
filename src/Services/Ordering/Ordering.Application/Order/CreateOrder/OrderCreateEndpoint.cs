using Ordering.Domain.ValueObjects;
using Ordering.Domain.Entity;
using BuildingBlocks;
using MediatR;
using Ordering.Domain.Interface;
using Ordering.Application.EventHandlers.DomainEvents;

namespace Ordering.Application.Order.CreateOrder;

public record CreateOrderEndpoint(Guid CustomerId,
    ShippingAddress Address,
    List<OrderItem> Items
) : ICommand<CreateOrderResult>;

public record CreateOrderResult(Guid OrderId);

public class OrderCreateHandler(IOrderRepository repository,DomainEventDispatcher dispatcher) : IRequestHandler<CreateOrderEndpoint, CreateOrderResult>
{
    public async Task<CreateOrderResult> Handle(CreateOrderEndpoint request, CancellationToken cancellationToken)
    {
        Domain.Entity.Order order = new Domain.Entity.Order(request.CustomerId, request.Address);
        foreach (var items in request.Items)
        {
            order.AddItem(items);
        }
        order.RaiseOrderCreatedDomainEvent();
         await repository.AddAsync(order);
        await dispatcher.DispatchEvent(order);
        return new CreateOrderResult(order.OrderId);
    }
}