using Ordering.Domain.Entity;
using Ordering.Domain.Interface;
using Microsoft.EntityFrameworkCore;

namespace Ordering.Infastructure.Repository;

public class OutboxMessageRepository(OrderDbContext context) : IMessageOrder
{
    public async Task<Guid> AddAsync(OutboxMessage message)
    {
        await context.OutboxMessages.AddAsync(message);
        return message.Id;
    }

    public async Task<OutboxMessage?> FindById(Guid messageId)
    {
        var messageDetail = await context.OutboxMessages.FirstOrDefaultAsync(x => x.Id == messageId);
        if (messageDetail == null)
        {
            return null;
        }
        return messageDetail;
    }

    public async Task<List<OutboxMessage>> GetPendingMessageAsync(CancellationToken cancellationToken)
    {
       return await context.OutboxMessages.Where(x => x.ProcessedOn == null).OrderBy(x => x.OccurredOn).Take(50).ToListAsync();
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await context.SaveChangesAsync(cancellationToken);
    }
}
