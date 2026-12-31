using Ordering.Domain.Entity;
namespace Ordering.Domain.Interface;

public interface IProcessedMessageRepository
{
    Task<bool> ExistsAsync(string messageId, CancellationToken cancellationToken);
    Task AddAsync(ProcessedMessage processedMessage, CancellationToken cancellationToken);
    
}
