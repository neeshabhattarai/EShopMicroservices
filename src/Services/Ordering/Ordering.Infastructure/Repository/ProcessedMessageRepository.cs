using Microsoft.EntityFrameworkCore;
using Ordering.Domain.Entity;
using Ordering.Domain.Interface;

namespace Ordering.Infastructure.Repository;

public class ProcessedMessageRepository(OrderDbContext dbContext) : IProcessedMessageRepository
{
    public async Task AddAsync(ProcessedMessage processedMessage, CancellationToken cancellationToken)
    {
        await dbContext.AddAsync(processedMessage);
    }

    public async Task<bool> ExistsAsync(string messageId, CancellationToken cancellationToken)
    {
        return await dbContext.OutboxMessages.AnyAsync(x => x.MessageId == messageId);      
    }
}
