using MediatR;
using Ordering.Domain.Entity;

namespace Ordering.Application.EventHandlers.DomainEvents;

public class DomainEventDispatcher(IMediator mediator)
{
    public async Task DispatchEvent(Domain.Entity.Order order)
    {
        foreach (var domainEvent in order.DomainEvents)
        {
            await mediator.Publish(domainEvent);
        }
        order.ClearDomainEvents();
    
    }

}
