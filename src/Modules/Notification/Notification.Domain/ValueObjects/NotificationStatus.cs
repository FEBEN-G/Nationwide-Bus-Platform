using BusPlatform.Shared.Domain.Common;

namespace Notification.Domain.ValueObjects;

public class NotificationStatus : ValueObject
{
    public string Value { get; private set; }

    private NotificationStatus() { }

    private NotificationStatus(string value) => Value = value;

    public static NotificationStatus Pending() => new("Pending");
    public static NotificationStatus Scheduled() => new("Scheduled");
    public static NotificationStatus Sent() => new("Sent");
    public static NotificationStatus Delivered() => new("Delivered");
    public static NotificationStatus Read() => new("Read");
    public static NotificationStatus Failed() => new("Failed");
    public static NotificationStatus Cancelled() => new("Cancelled");

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}
