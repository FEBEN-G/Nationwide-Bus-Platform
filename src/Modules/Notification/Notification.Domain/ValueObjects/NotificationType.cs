using BusPlatform.Shared.Domain.Common;

namespace Notification.Domain.ValueObjects;

public class NotificationType : ValueObject
{
    public string Value { get; private set; }

    private NotificationType() { }

    private NotificationType(string value) => Value = value;

    public static NotificationType BookingConfirmed() => new("BookingConfirmed");
    public static NotificationType PaymentFailed() => new("PaymentFailed");
    public static NotificationType TripReminder() => new("TripReminder");
    public static NotificationType DisputeUpdate() => new("DisputeUpdate");
    public static NotificationType RefundIssued() => new("RefundIssued");
    public static NotificationType General() => new("General");

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}
