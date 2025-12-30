namespace BusPlatform.Shared.Infrastructure.Outbox;

public class OutboxMessage
{
    public Guid Id { get; private set; }
    public string Type { get; private set; } = default!;
    public string Content { get; private set; } = default!;
    public DateTime OccurredOn { get; private set; }
    public DateTime? ProcessedOn { get; private set; }
    public string? Error { get; private set; }
    public int RetryCount { get; private set; }
    
    // For EF Core
    private OutboxMessage() { }
    
    public OutboxMessage(string type, string content)
    {
        Id = Guid.NewGuid();
        Type = type;
        Content = content;
        OccurredOn = DateTime.UtcNow;
        RetryCount = 0;
    }
    
    public void MarkAsProcessed()
    {
        ProcessedOn = DateTime.UtcNow;
        // Error = null; // Optional: clear error if retry succeeds
    }
    
    public void MarkAsFailed(string error)
    {
        Error = error;
        RetryCount++;
    }
}
