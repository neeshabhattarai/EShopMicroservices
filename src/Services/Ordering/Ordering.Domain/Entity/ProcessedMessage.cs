namespace Ordering.Domain.Entity;

public class ProcessedMessage
{
    public Guid Id { get; private set; }
    public string MessageId { get; private set; }
    public DateTime ProcessedOn { get; private set; }

    public ProcessedMessage(string messageId)
    {
        ArgumentException.ThrowIfNullOrEmpty(messageId);

        Id = Guid.NewGuid();
        MessageId = messageId;
        ProcessedOn = DateTime.UtcNow;
    }
}