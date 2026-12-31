using System.Security.Cryptography.X509Certificates;
using BuildingBlocks;
using BuildingBlocks.CQRS;
using MediatR;
using Ordering.Domain.Enum;
using Ordering.Domain.Interface;
using Microsoft.AspNetCore.Components;
using Ordering.Application.EventHandlers.DomainEvents;
using Ordering.Application.Abstraction;
using Microsoft.Extensions.Logging;

namespace Ordering.Application.Order.ConfirmOrder;

public record ConfirmOrderCommand(Guid orderId) : ICommand<ConfirmOrderResult>;
public record ConfirmOrderResult(Guid orderId);

public class ConfirmOrderEndpoints(IOrderRepository orderRepository,DomainEventDispatcher dispatcher,IUnitOfWork unitofwork,ILogger<ConfirmOrderEndpoints> orderLogger) : ICommandHandler<ConfirmOrderCommand, ConfirmOrderResult>
{
    public async Task<ConfirmOrderResult> Handle(ConfirmOrderCommand request, CancellationToken cancellationToken)
    {
            await unitofwork.BeginTransactionAsync(cancellationToken);
        try
        {

        var order = await orderRepository.FindById(request.orderId);
            order.ConfirmOrder();
            await orderRepository.UpdateAsync(order);
            await dispatcher.DispatchEvent(order);
            await unitofwork.SaveChangesAsync(cancellationToken);
            await unitofwork.CommitTransactionAsync(cancellationToken);

            return new ConfirmOrderResult(order.OrderId);
        }
        catch (Exception e)
        {
            orderLogger.LogError(e, e.Message);
            await unitofwork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }
}
