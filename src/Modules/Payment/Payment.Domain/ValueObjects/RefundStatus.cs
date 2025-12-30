using BusPlatform.Shared.Domain.Common;

namespace Payment.Domain.ValueObjects;

public class RefundStatus : ValueObject
{
    public string Value { get; private set; } = default!;

    public static RefundStatus Requested() => new("Requested");
    public static RefundStatus Approved() => new("Approved");
    public static RefundStatus Rejected() => new("Rejected");
    public static RefundStatus Processed() => new("Processed");

    private RefundStatus() { }
    private RefundStatus(string value) { Value = value; }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}
