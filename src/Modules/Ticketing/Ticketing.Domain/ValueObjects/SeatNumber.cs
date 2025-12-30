using BusPlatform.Shared.Domain.Common;
using BusPlatform.Shared.Domain.Exceptions;

namespace Ticketing.Domain.ValueObjects;

public class SeatNumber : ValueObject
{
    public string Value { get; }

    private SeatNumber() { }

    public SeatNumber(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException("Seat number cannot be empty");

        Value = value.Trim().ToUpper();
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;
}
