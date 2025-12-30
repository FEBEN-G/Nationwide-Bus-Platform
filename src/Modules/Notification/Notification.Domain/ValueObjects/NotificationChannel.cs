using BusPlatform.Shared.Domain.Common;

namespace Notification.Domain.ValueObjects;

public class NotificationChannel : ValueObject
{
    public string Value { get; private set; }

    private NotificationChannel() { }

    private NotificationChannel(string value) => Value = value;

    public static NotificationChannel Email() => new("Email");
    public static NotificationChannel SMS() => new("SMS");
    public static NotificationChannel Push() => new("Push");
    public static NotificationChannel InApp() => new("InApp");

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}
