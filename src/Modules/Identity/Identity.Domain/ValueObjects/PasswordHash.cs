using BusPlatform.Shared.Domain.Common;
using BusPlatform.Shared.Domain.Exceptions;

namespace Identity.Domain.ValueObjects;

public class PasswordHash : ValueObject
{
    public string Value { get; private set; } = default!;

    private PasswordHash() { }

    // In a real app, logic to hash/validate would be in a service, 
    // but the VO holds the hashed state.
    public PasswordHash(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
             throw new DomainException("Password hash cannot be empty");
             
        Value = value;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}
