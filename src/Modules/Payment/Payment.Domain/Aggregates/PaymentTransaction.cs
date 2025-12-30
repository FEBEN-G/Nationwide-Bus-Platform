using BusPlatform.Shared.Domain.Common;
using BusPlatform.Shared.Domain.Exceptions;
using Payment.Domain.DomainEvents;
using Payment.Domain.Entities;
using Payment.Domain.Rules;
using Payment.Domain.ValueObjects;
using Ticketing.Domain.ValueObjects;

namespace Payment.Domain.Aggregates;

public class PaymentTransaction : BaseAggregateRoot
{
    // Properties
    public Guid BookingId { get; private set; }
    public Guid PassengerId { get; private set; }
    public Money Amount { get; private set; } = default!;
    public PaymentMethod PaymentMethod { get; private set; } = default!;
    public PaymentStatus Status { get; private set; } = default!;
    public DateTime TransactionDate { get; private set; }
    public string ReferenceNumber { get; private set; } = default!;
    public string? FailureReason { get; private set; }
    public Money? RefundedAmount { get; private set; }
    public DateTime? RefundedAt { get; private set; }
    
    // Navigation
    private readonly List<RefundRequest> _refundRequests = new();
    public IReadOnlyCollection<RefundRequest> RefundRequests => _refundRequests.AsReadOnly();
    
    // Constructor
    private PaymentTransaction() { }
    
    public PaymentTransaction(Guid bookingId, Guid passengerId, Money amount, 
                            PaymentMethod paymentMethod, string referenceNumber)
    {
        CheckRule(new PaymentAmountMustBePositiveRule(amount));
        
        Id = Guid.NewGuid();
        BookingId = bookingId;
        PassengerId = passengerId;
        Amount = amount;
        PaymentMethod = paymentMethod;
        Status = PaymentStatus.Pending();
        TransactionDate = DateTime.UtcNow;
        ReferenceNumber = referenceNumber;
        
        AddDomainEvent(new PaymentCreated(Id, bookingId, passengerId, amount));
    }
    
    // Domain Methods
    public void Process()
    {
        CheckRule(new PaymentMustBePendingRule(Status));
        
        Status = PaymentStatus.Processing();
        MarkAsUpdated();
        
        AddDomainEvent(new PaymentProcessing(Id, BookingId));
    }
    
    public void Complete(string transactionId)
    {
        CheckRule(new PaymentMustBeProcessingRule(Status));
        
        Status = PaymentStatus.Completed();
        ReferenceNumber = transactionId;
        MarkAsUpdated();
        
        AddDomainEvent(new PaymentSucceeded(Id, BookingId, PassengerId, Amount));
    }
    
    public void Fail(string reason)
    {
        CheckRule(new PaymentCanFailRule(Status));
        
        Status = PaymentStatus.Failed();
        FailureReason = reason;
        MarkAsUpdated();
        
        AddDomainEvent(new PaymentFailed(Id, BookingId, PassengerId, reason));
    }
    
    public RefundRequest RequestRefund(Money amount, string reason)
    {
        CheckRule(new PaymentCanBeRefundedRule(Status));
        CheckRule(new RefundAmountCannotExceedPaymentRule(amount, Amount, _refundRequests));
        
        var refundRequest = new RefundRequest(Id, amount, reason);
        _refundRequests.Add(refundRequest);
        
        AddDomainEvent(new RefundRequested(Id, refundRequest.Id, amount, reason));
        
        return refundRequest;
    }
    
    public void ProcessRefund(Guid refundRequestId)
    {
        var refundRequest = _refundRequests.FirstOrDefault(r => r.Id == refundRequestId);
        if (refundRequest == null)
            throw new DomainException($"Refund request {refundRequestId} not found");
        
        refundRequest.Approve();
        RefundedAmount = (RefundedAmount ?? new Money(0, Amount.Currency)) + refundRequest.Amount;
        RefundedAt = DateTime.UtcNow;
        
        if (RefundedAmount?.Amount == Amount.Amount)
        {
            Status = PaymentStatus.Refunded();
        }
        else
        {
            Status = PaymentStatus.PartiallyRefunded();
        }
        
        MarkAsUpdated();
        
        AddDomainEvent(new RefundIssued(Id, refundRequestId, refundRequest.Amount));
    }
    
    // Business Rules
    public bool IsSuccessful() => Status.Value == "Completed";
    public bool IsRefundable() => Status.CanRefund();
    public Money GetNetAmount() => RefundedAmount != null ? Amount - RefundedAmount : Amount;
}
