using BusPlatform.Shared.Domain.Common;

namespace Support.Domain.ValueObjects;

public class SenderRole : ValueObject
{
    public string Value { get; private set; }

    private SenderRole() { }

    private SenderRole(string value) => Value = value;

    public static SenderRole Passenger() => new("Passenger");
    public static SenderRole Agent() => new("Agent");
    public static SenderRole System() => new("System");

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}
