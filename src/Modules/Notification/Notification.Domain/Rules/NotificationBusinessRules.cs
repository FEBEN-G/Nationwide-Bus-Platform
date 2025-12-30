using BusPlatform.Shared.Domain.Common;
using Notification.Domain.ValueObjects;

namespace Notification.Domain.Rules;

public class NotificationMustHaveValidChannelsRule : IBusinessRule
{
    private readonly List<NotificationChannel> _channels;
    public NotificationMustHaveValidChannelsRule(List<NotificationChannel> channels) => _channels = channels;
    public bool IsBroken() => _channels == null || !_channels.Any();
    public string Message => "Notification must have at least one channel.";
}

public class NotificationTitleRequiredRule : IBusinessRule
{
    private readonly string _title;
    public NotificationTitleRequiredRule(string title) => _title = title;
    public bool IsBroken() => string.IsNullOrWhiteSpace(_title);
    public string Message => "Notification title is required.";
}

public class NotificationCanBeScheduledRule : IBusinessRule
{
    private readonly NotificationStatus _status;
    private readonly DateTime _scheduledFor;
    
    public NotificationCanBeScheduledRule(NotificationStatus status, DateTime scheduledFor)
    {
        _status = status;
        _scheduledFor = scheduledFor;
    }
    
    public bool IsBroken()
    {
        if (_status.Value != "Pending") return true;
        if (_scheduledFor <= DateTime.UtcNow) return true;
        return false;
    }
    public string Message => "Notification can only be scheduled from 'Pending' state and for future time.";
}

public class NotificationCanBeSentRule : IBusinessRule
{
    private readonly NotificationStatus _status;
    private readonly DateTime? _scheduledFor;
    
    public NotificationCanBeSentRule(NotificationStatus status, DateTime? scheduledFor)
    {
        _status = status;
        _scheduledFor = scheduledFor;
    }
    
    public bool IsBroken()
    {
        // Can send if Pending OR if Scheduled and time has passed (simulated logic)
        // Usually, the Job would pick it up.
        if (_status.Value != "Pending" && _status.Value != "Scheduled") return true;
        
        return false;
    }
    public string Message => "Notification is not in a sendable state.";
}

public class NotificationCanBeMarkedAsReadRule : IBusinessRule
{
    private readonly NotificationStatus _status;
    public NotificationCanBeMarkedAsReadRule(NotificationStatus status) => _status = status;
    public bool IsBroken() => _status.Value != "Sent" && _status.Value != "Delivered";
    public string Message => "Notification must be sent or delivered to be marked read.";
}

public class NotificationCanBeResentRule : IBusinessRule
{
    private readonly NotificationStatus _status;
    public NotificationCanBeResentRule(NotificationStatus status) => _status = status;
    public bool IsBroken() => _status.Value != "Failed" && _status.Value != "Sent"; // Assuming resend logic allows resending sent ones (e.g. didn't receive)
    public string Message => "Notification cannot be resent from current status.";
}

public class NotificationCanBeCancelledRule : IBusinessRule
{
    private readonly NotificationStatus _status;
    public NotificationCanBeCancelledRule(NotificationStatus status) => _status = status;
    public bool IsBroken() => _status.Value != "Pending" && _status.Value != "Scheduled";
    public string Message => "Only Pending or Scheduled notifications can be cancelled.";
}
