using BusPlatform.Shared.Domain.Common;
using BusPlatform.Shared.Domain.Exceptions;

namespace Provider.Domain.ValueObjects;

public class ContactInfo : ValueObject
{
    public string Phone { get; private set; } = default!;
    public string Email { get; private set; } = default!;
    public string Website { get; private set; } = default!;

    private ContactInfo() { }

    public ContactInfo(string phone, string email, string website)
    {
        if(string.IsNullOrWhiteSpace(phone)) throw new DomainException("Phone is required");
        if(string.IsNullOrWhiteSpace(email)) throw new DomainException("Email is required");

        Phone = phone;
        Email = email;
        Website = website;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Phone;
        yield return Email;
        yield return Website;
    }
}
