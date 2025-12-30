using BusPlatform.Shared.Domain.Common;

namespace Support.Domain.ValueObjects;

public class DisputeReason : ValueObject
{
    public string Value { get; private set; }

    private DisputeReason() { }

    private DisputeReason(string value)
    {
        Value = value;
    }
    
    public static DisputeReason LateBus() => new("LateBus");
    public static DisputeReason LostLuggage() => new("LostLuggage");
    public static DisputeReason RudeStaff() => new("RudeStaff");
    public static DisputeReason PaymentIssue() => new("PaymentIssue");
    public static DisputeReason Other(string reason) => new(reason);
    
    public bool IsRefundRelated() => Value == "PaymentIssue" || Value == "LateBus";

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}
