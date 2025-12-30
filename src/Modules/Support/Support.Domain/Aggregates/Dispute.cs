using BusPlatform.Shared.Domain.Common;
using Support.Domain.DomainEvents;
using Support.Domain.Entities;
using Support.Domain.Rules;
using Support.Domain.ValueObjects;

namespace Support.Domain.Aggregates;

public class Dispute : BaseAggregateRoot
{
    public Guid BookingId { get; private set; }
    public Guid PassengerId { get; private set; }
    public DisputeReason Reason { get; private set; } = default!;
    public string Description { get; private set; } = default!;
    public DisputeStatus Status { get; private set; } = default!;
    public DateTime OpenedAt { get; private set; }
    public DateTime? ResolvedAt { get; private set; }
    public string? Resolution { get; private set; }
    public Guid? AssignedTo { get; private set; }
    public string? RejectionReason { get; private set; }
    
    private readonly List<DisputeMessage> _messages = new();
    public IReadOnlyCollection<DisputeMessage> Messages => _messages.AsReadOnly();
    
    private Dispute() { }
    
    public Dispute(Guid bookingId, Guid passengerId, DisputeReason reason, string description)
    {
        CheckRule(new DisputeMustBeWithinTimeframeRule()); 
        CheckRule(new DisputeDescriptionRequiredRule(description));
        
        Id = Guid.NewGuid();
        BookingId = bookingId;
        PassengerId = passengerId;
        Reason = reason;
        Description = description;
        Status = DisputeStatus.Opened();
        OpenedAt = DateTime.UtcNow;
        
        AddDomainEvent(new DisputeOpened(Id, bookingId, passengerId, reason));
    }
    
    public void AddMessage(SenderRole senderRole, string messageText, bool isInternal = false)
    {
        CheckRule(new DisputeCanAddMessageRule(Status));
        
        var message = new DisputeMessage(Id, senderRole, messageText, isInternal);
        _messages.Add(message);
        
        AddDomainEvent(new DisputeMessageAdded(Id, message.Id, senderRole));
    }
    
    public void AssignTo(Guid agentId)
    {
        CheckRule(new DisputeCanBeAssignedRule(Status));
        
        AssignedTo = agentId;
        Status = DisputeStatus.InReview();
        MarkAsUpdated();
    }
    
    public void Escalate()
    {
        CheckRule(new DisputeCanBeEscalatedRule(Status));
        
        Status = DisputeStatus.Escalated();
        MarkAsUpdated();
        
        AddDomainEvent(new DisputeEscalated(Id, BookingId, PassengerId));
    }
    
    public void Resolve(string resolution, Guid resolvedBy)
    {
        CheckRule(new DisputeCanBeResolvedRule(Status));
        
        Status = DisputeStatus.Resolved();
        Resolution = resolution;
        ResolvedAt = DateTime.UtcNow;
        AssignedTo = resolvedBy;
        MarkAsUpdated();
        
        AddDomainEvent(new DisputeResolved(Id, BookingId, PassengerId, resolution));
        
        if (Reason.IsRefundRelated())
        {
            AddDomainEvent(new RefundTriggered(Id, BookingId, PassengerId, Reason));
        }
    }
    
    public void Reject(string reason, Guid rejectedBy)
    {
        CheckRule(new DisputeCanBeRejectedRule(Status));
        
        Status = DisputeStatus.Rejected();
        RejectionReason = reason;
        ResolvedAt = DateTime.UtcNow;
        AssignedTo = rejectedBy;
        MarkAsUpdated();
        
        AddDomainEvent(new DisputeRejected(Id, BookingId, PassengerId, reason));
    }
    
    public void Reopen(string reason)
    {
        CheckRule(new DisputeCanBeReopenedRule(Status, ResolvedAt)); 
        
        Status = DisputeStatus.Reopened();
        RejectionReason = null;
        ResolvedAt = null;
        MarkAsUpdated();
        
        AddDomainEvent(new DisputeReopened(Id, BookingId, PassengerId, reason));
    }
}
