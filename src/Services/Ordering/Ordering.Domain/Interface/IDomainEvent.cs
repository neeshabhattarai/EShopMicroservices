using MediatR;

namespace Ordering.Domain.Interface;

public interface IDomainEvent:INotification
{
     DateTime OccuredOn { get; }
}
