using BusPlatform.Shared.Domain.Common;
using Payment.Domain.ValueObjects;
using Ticketing.Domain.ValueObjects;

namespace Payment.Domain.Entities;

public class RefundRequest : BaseEntity
{
    public Guid PaymentTransactionId { get; private set; }
    public Money Amount { get; private set; } = default!;
    public string Reason { get; private set; } = default!;
    public RefundStatus Status { get; private set; }
    public DateTime RequestedAt { get; private set; }
    public DateTime? ProcessedAt { get; private set; }

    private RefundRequest() { }

    public RefundRequest(Guid paymentTransactionId, Money amount, string reason)
    {
        PaymentTransactionId = paymentTransactionId;
        Amount = amount;
        Reason = reason;
        Status = RefundStatus.Requested();
        RequestedAt = DateTime.UtcNow;
    }

    public void Approve()
    {
        Status = RefundStatus.Approved();
        ProcessedAt = DateTime.UtcNow;
    }

    public void Reject()
    {
        Status = RefundStatus.Rejected();
        ProcessedAt = DateTime.UtcNow;
    }
}
