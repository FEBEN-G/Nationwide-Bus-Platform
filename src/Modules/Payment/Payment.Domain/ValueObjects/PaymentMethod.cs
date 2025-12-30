using BusPlatform.Shared.Domain.Common;
using BusPlatform.Shared.Domain.Exceptions;

namespace Payment.Domain.ValueObjects;

public class PaymentMethod : ValueObject
{
    public string Method { get; private set; } = default!; // CreditCard, MobileBanking, BankTransfer, Cash
    public string Provider { get; private set; } = default!;
    public string LastFourDigits { get; private set; } = default!;
    public string? ExpiryDate { get; private set; }
    public bool IsSaved { get; private set; }
    
    private PaymentMethod() { }
    
    public PaymentMethod(string method, string provider, string lastFourDigits = "", 
                        string? expiryDate = null, bool isSaved = false)
    {
        var validMethods = new[] { "CreditCard", "DebitCard", "MobileBanking", "BankTransfer", "Cash" };
        if (!validMethods.Contains(method))
            throw new DomainException($"Invalid payment method: {method}");
        
        Method = method;
        Provider = provider;
        LastFourDigits = lastFourDigits;
        ExpiryDate = expiryDate;
        IsSaved = isSaved;
    }
    
    public string Mask()
    {
        return Method switch
        {
            "CreditCard" or "DebitCard" => $"**** **** **** {LastFourDigits}",
            "MobileBanking" => $"{Provider} ••••",
            _ => Method
        };
    }
    
    public bool IsCard() => Method is "CreditCard" or "DebitCard";
    public bool IsDigital() => Method is "MobileBanking" or "BankTransfer";
    
    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Method;
        yield return Provider;
        yield return LastFourDigits;
        yield return ExpiryDate ?? string.Empty;
        yield return IsSaved;
    }
}
