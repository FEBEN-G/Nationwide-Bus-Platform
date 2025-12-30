using BusPlatform.Shared.Domain.Common;

namespace Payment.Domain.ValueObjects;

public class PaymentStatus : ValueObject
{
    public string Value { get; private set; } = default!;

    public static PaymentStatus Pending() => new("Pending");
    public static PaymentStatus Processing() => new("Processing");
    public static PaymentStatus Completed() => new("Completed");
    public static PaymentStatus Failed() => new("Failed");
    public static PaymentStatus Refunded() => new("Refunded");
    public static PaymentStatus PartiallyRefunded() => new("PartiallyRefunded");

    private PaymentStatus() { }
    private PaymentStatus(string value) { Value = value; }

    public bool CanRefund() => Value == "Completed" || Value == "PartiallyRefunded";

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}
