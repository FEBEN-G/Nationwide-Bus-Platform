using BusPlatform.Shared.Domain.Common;
using Payment.Domain.Entities;
using Payment.Domain.ValueObjects;
using Ticketing.Domain.ValueObjects;

namespace Payment.Domain.Rules;

public class PaymentAmountMustBePositiveRule : IBusinessRule
{
    private readonly Money _amount;
    public PaymentAmountMustBePositiveRule(Money amount) => _amount = amount;
    public bool IsBroken() => _amount.Amount <= 0;
    public string Message => "Payment amount must be positive";
}

public class PaymentMustBePendingRule : IBusinessRule
{
    private readonly PaymentStatus _status;
    public PaymentMustBePendingRule(PaymentStatus status) => _status = status;
    public bool IsBroken() => _status.Value != "Pending";
    public string Message => "Payment is not in pending state";
}

public class PaymentMustBeProcessingRule : IBusinessRule
{
    private readonly PaymentStatus _status;
    public PaymentMustBeProcessingRule(PaymentStatus status) => _status = status;
    public bool IsBroken() => _status.Value != "Processing";
    public string Message => "Payment is not in processing state";
}

public class PaymentCanFailRule : IBusinessRule
{
    private readonly PaymentStatus _status;
    public PaymentCanFailRule(PaymentStatus status) => _status = status;
    public bool IsBroken() => _status.Value == "Completed" || _status.Value == "Refunded";
    public string Message => "Cannot fail a completed or refunded payment";
}

public class PaymentCanBeRefundedRule : IBusinessRule
{
    private readonly PaymentStatus _status;
    public PaymentCanBeRefundedRule(PaymentStatus status) => _status = status;
    public bool IsBroken() => !_status.CanRefund();
    public string Message => "Payment cannot be refunded in current state";
}

public class RefundAmountCannotExceedPaymentRule : IBusinessRule
{
    private readonly Money _requestedAmount;
    private readonly Money _totalAmount;
    private readonly IEnumerable<RefundRequest> _existingRequests;

    public RefundAmountCannotExceedPaymentRule(Money requestedAmount, Money totalAmount, IEnumerable<RefundRequest> existingRequests)
    {
        _requestedAmount = requestedAmount;
        _totalAmount = totalAmount;
        _existingRequests = existingRequests;
    }

    public bool IsBroken()
    {
        var alreadyRefundedOrRequested = _existingRequests
            .Where(r => r.Status.Value != "Rejected")
            .Sum(r => r.Amount.Amount);
            
        return (alreadyRefundedOrRequested + _requestedAmount.Amount) > _totalAmount.Amount;
    }
    public string Message => "Refund amount exceeds remaining payment amount";
}
