using BusPlatform.Shared.Domain.Common;
using BusPlatform.Shared.Domain.Exceptions;
using System.Text.RegularExpressions;

namespace Identity.Domain.ValueObjects;

public class Email : ValueObject
{
    // Simple regex for demonstration
    private const string Pattern = @"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$";

    public string Value { get; private set; } = default!;

    private Email() { }

    public Email(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException("Email cannot be empty");

        if (!Regex.IsMatch(value, Pattern))
             throw new DomainException("Invalid email format");

        Value = value.Trim().ToLowerInvariant();
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public static implicit operator string(Email email) => email.Value;
}
