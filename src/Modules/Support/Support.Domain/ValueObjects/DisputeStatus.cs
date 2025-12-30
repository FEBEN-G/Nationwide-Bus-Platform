using BusPlatform.Shared.Domain.Common;

namespace Support.Domain.ValueObjects;

public class DisputeStatus : ValueObject
{
    public string Value { get; private set; }

    private DisputeStatus() { }

    private DisputeStatus(string value)
    {
        Value = value;
    }

    public static DisputeStatus Opened() => new("Opened");
    public static DisputeStatus InReview() => new("InReview");
    public static DisputeStatus Escalated() => new("Escalated");
    public static DisputeStatus Resolved() => new("Resolved");
    public static DisputeStatus Rejected() => new("Rejected");
    public static DisputeStatus Reopened() => new("Reopened");

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}
