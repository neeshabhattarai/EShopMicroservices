using Ordering.Domain.Entity;
using System.Collections.Generic;

namespace Ordering.Domain.Interface;

public interface IMessageOrder
{
    Task<Guid> AddAsync(OutboxMessage message);
    Task<OutboxMessage?> FindById(Guid messageId);
    Task<List<OutboxMessage>> GetPendingMessageAsync(CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
