using BusPlatform.Shared.Domain.Common;
using BusPlatform.Shared.Domain.Exceptions;
using Fraud.Domain.ValueObjects;
using Fraud.Domain.Rules;
using Fraud.Domain.DomainEvents;

namespace Fraud.Domain.Aggregates;

public class FraudAlert : BaseAggregateRoot
{
    public Guid UserId { get; private set; }
    public Guid? BookingId { get; private set; }
    public Guid? PaymentId { get; private set; }
    public AlertType AlertType { get; private set; } = default!;
    public SeverityLevel Severity { get; private set; } = default!;
    public string Description { get; private set; } = default!;
    public DateTime DetectedAt { get; private set; }
    public AlertStatus Status { get; private set; } = default!;
    public decimal ConfidenceScore { get; private set; } // 0-100
    public Dictionary<string, decimal> Features { get; private set; } = new();
    public string? InvestigationNotes { get; private set; }
    public DateTime? ResolvedAt { get; private set; }
    public Guid? ResolvedBy { get; private set; }
    public bool IsConfirmedFraud { get; private set; }
    public string? ResolutionNotes { get; private set; }
    
    private FraudAlert() { }
    
    public FraudAlert(Guid userId, Guid? bookingId, Guid? paymentId, AlertType alertType,
                     SeverityLevel severity, string description, decimal confidenceScore,
                     Dictionary<string, decimal>? features = null)
    {
        CheckRule(new ConfidenceScoreMustBeValidRule(confidenceScore));
        CheckRule(new AlertDescriptionRequiredRule(description));
        
        Id = Guid.NewGuid();
        UserId = userId;
        BookingId = bookingId;
        PaymentId = paymentId;
        AlertType = alertType;
        Severity = severity;
        Description = description;
        DetectedAt = DateTime.UtcNow;
        Status = AlertStatus.Active();
        ConfidenceScore = confidenceScore;
        Features = features ?? new Dictionary<string, decimal>();
        IsConfirmedFraud = false;
        
        AddDomainEvent(new FraudAlertRaised(Id, userId, bookingId, paymentId, alertType, severity));
    }
    
    public void Investigate(Guid investigatorId, string notes)
    {
        CheckRule(new AlertCanBeInvestigatedRule(Status));
        Status = AlertStatus.Investigating();
        InvestigationNotes = notes;
        MarkAsUpdated();
        AddDomainEvent(new FraudAlertInvestigated(Id, investigatorId));
    }
    
    public void Resolve(bool isFraud, Guid resolvedBy, string resolutionNotes)
    {
        CheckRule(new AlertCanBeResolvedRule(Status));
        Status = AlertStatus.Resolved();
        ResolvedAt = DateTime.UtcNow;
        ResolvedBy = resolvedBy;
        ResolutionNotes = resolutionNotes;
        IsConfirmedFraud = isFraud;
        MarkAsUpdated();
        AddDomainEvent(new FraudAlertResolved(Id, isFraud, resolvedBy));
        if (isFraud) AddDomainEvent(new FraudConfirmed(Id, UserId, BookingId, PaymentId));
    }
    
    public void MarkAsFalsePositive(Guid resolvedBy)
    {
        Status = AlertStatus.FalsePositive();
        ResolvedAt = DateTime.UtcNow;
        ResolvedBy = resolvedBy;
        IsConfirmedFraud = false;
        ResolutionNotes = "Marked as false positive";
        MarkAsUpdated();
        AddDomainEvent(new FraudAlertFalsePositive(Id, resolvedBy));
    }
}
