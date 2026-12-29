using Ordering.Domain.Entity;

namespace Ordering.Domain.Interface;

public interface IMessageOrder
{
    Task<Guid> AddAsync(OutboxMessage message);
    Task<OutboxMessage?> FindById(Guid messageId); 
}
