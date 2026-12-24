using System.Security.Cryptography.X509Certificates;
using BuildingBlocks;
using BuildingBlocks.CQRS;
using MediatR;
using Ordering.Domain.Enum;
using Ordering.Domain.Interface;
using Microsoft.AspNetCore.Components;
using Ordering.Application.EventHandlers.DomainEvents;

namespace Ordering.Application.Order.ConfirmOrder;

public record ConfirmOrderCommand(Guid orderId) : ICommand<ConfirmOrderResult>;
public record ConfirmOrderResult(Guid orderId);

public class ConfirmOrderEndpoints(IOrderRepository orderRepository,DomainEventDispatcher dispatcher) : ICommandHandler<ConfirmOrderCommand, ConfirmOrderResult>
{
    public async Task<ConfirmOrderResult> Handle(ConfirmOrderCommand request, CancellationToken cancellationToken)
    {
        Console.WriteLine(request.orderId);
        var order = await orderRepository.FindById(request.orderId);
        order.ConfirmOrder();
        await orderRepository.UpdateAsync(order);
        await dispatcher.DispatchEvent(order);
        return new ConfirmOrderResult(order.OrderId);
    }
}
