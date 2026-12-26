namespace Ordering.Domain.Entity;

public class OutboxMessage
{
    public Guid Id { get; private set; }
    public string Type { get; private set; } = default!;
    public string Content { get; private set; } = default!;
    public DateTime OccurredOn { get; private set; }
    public DateTime? ProcessedOn { get; private set; }
    public string? Error { get; private set; }
    public OutboxMessage(string type, string content)
    {
        ArgumentException.ThrowIfNullOrEmpty(type);
        ArgumentException.ThrowIfNullOrEmpty(content);
        this.Id = Guid.NewGuid();
        this.Type = type;
        this.Content = content;
        this.OccurredOn = DateTime.UtcNow;
    }
    public void MarkAsProcessed()
    {
        this.ProcessedOn = DateTime.UtcNow;
        this.Error = null;
    }
    public void MarkAsFailed(string error)
    {
        ArgumentException.ThrowIfNullOrEmpty(error);
        this.Error = error;
    }
}
