using BusPlatform.Shared.Domain.Common;
using BusPlatform.Shared.Domain.Exceptions;
using Notification.Domain.DomainEvents;
using Notification.Domain.Rules;
using Notification.Domain.ValueObjects;

namespace Notification.Domain.Aggregates;

public class Notification : BaseAggregateRoot
{
    public Guid UserId { get; private set; }
    public string Title { get; private set; } = default!;
    public string Message { get; private set; } = default!;
    public NotificationType Type { get; private set; } = default!;
    public NotificationStatus Status { get; private set; } = default!;
    // CreatedAt inherited from BaseEntity
    public DateTime? ScheduledFor { get; private set; }
    public DateTime? SentAt { get; private set; }
    public DateTime? DeliveredAt { get; private set; }
    public DateTime? ReadAt { get; private set; }
    public Guid ReferenceId { get; private set; }
    public string ReferenceType { get; private set; } = default!;
    public List<NotificationChannel> Channels { get; private set; } = new();
    
    // Complex type for EF Core mapping usually needs careful handling or JSON conversion.
    // For simplicity in DDD Entity, we use a Dictionary, but EF Core might need a value converter or Owned Entity for KVP.
    // We will assume infrastructure handles JSON serialization for this property.
    public Dictionary<string, string> Metadata { get; private set; } = new();
    
    private Notification() { }
    
    public Notification(Guid userId, string title, string message, 
                       NotificationType type, Guid referenceId, string referenceType,
                       List<NotificationChannel> channels)
    {
        CheckRule(new NotificationMustHaveValidChannelsRule(channels));
        CheckRule(new NotificationTitleRequiredRule(title));
        
        Id = Guid.NewGuid();
        UserId = userId;
        Title = title;
        Message = message;
        Type = type;
        Status = NotificationStatus.Pending();
        CreatedAt = DateTime.UtcNow;
        ReferenceId = referenceId;
        ReferenceType = referenceType;
        Channels = channels;
        Metadata = new Dictionary<string, string>();
        
        AddDomainEvent(new NotificationCreated(Id, userId, type, referenceId));
    }
    
    public void Schedule(DateTime scheduleFor)
    {
        CheckRule(new NotificationCanBeScheduledRule(Status, scheduleFor));
        
        ScheduledFor = scheduleFor;
        Status = NotificationStatus.Scheduled();
        MarkAsUpdated();
    }
    
    public void Send()
    {
        CheckRule(new NotificationCanBeSentRule(Status, ScheduledFor));
        
        Status = NotificationStatus.Sent();
        SentAt = DateTime.UtcNow;
        MarkAsUpdated();
        
        AddDomainEvent(new NotificationSent(Id, UserId, Type, Channels));
    }
    
    public void MarkDelivered(string channel)
    {
        if (Status.Value != "Sent")
            throw new DomainException("Notification must be sent before marking as delivered");
        
        DeliveredAt = DateTime.UtcNow;
        Status = NotificationStatus.Delivered();
        MarkAsUpdated();
    }
    
    public void MarkRead()
    {
        CheckRule(new NotificationCanBeMarkedAsReadRule(Status));
        
        ReadAt = DateTime.UtcNow;
        Status = NotificationStatus.Read();
        MarkAsUpdated();
    }
    
    public void Resend()
    {
        CheckRule(new NotificationCanBeResentRule(Status));
        
        Status = NotificationStatus.Pending();
        SentAt = null;
        DeliveredAt = null;
        MarkAsUpdated();
        
        AddDomainEvent(new NotificationResent(Id, UserId));
    }
    
    public void Cancel()
    {
        CheckRule(new NotificationCanBeCancelledRule(Status));
        
        Status = NotificationStatus.Cancelled();
        MarkAsUpdated();
    }
    
    public void AddMetadata(string key, string value)
    {
        Metadata[key] = value;
        MarkAsUpdated();
    }
    
    public bool IsDeliverable()
    {
        if (Status.Value == "Cancelled" || Status.Value == "Failed")
            return false;
            
        if (ScheduledFor.HasValue && ScheduledFor > DateTime.UtcNow)
            return false;
            
        return true;
    }
    
    public TimeSpan? GetDeliveryTime()
    {
        if (SentAt == null || DeliveredAt == null)
            return null;
            
        return DeliveredAt.Value - SentAt.Value;
    }
}
