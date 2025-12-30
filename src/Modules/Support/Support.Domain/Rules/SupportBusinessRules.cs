using BusPlatform.Shared.Domain.Common;
using Support.Domain.ValueObjects;

namespace Support.Domain.Rules;

public class DisputeMustBeWithinTimeframeRule : IBusinessRule
{
    public bool IsBroken() => false; // Validated via Service usually
    public string Message => "Disputes can must be opened within 30 days of trip.";
}

public class DisputeDescriptionRequiredRule : IBusinessRule
{
    private readonly string _description;
    public DisputeDescriptionRequiredRule(string description) => _description = description;
    public bool IsBroken() => string.IsNullOrWhiteSpace(_description);
    public string Message => "Dispute description is required.";
}

public class DisputeCanAddMessageRule : IBusinessRule
{
    private readonly DisputeStatus _status;
    public DisputeCanAddMessageRule(DisputeStatus status) => _status = status;
    public bool IsBroken() => _status.Value == "Resolved" || _status.Value == "Rejected";
    public string Message => "Cannot add messages to a closed dispute.";
}

public class DisputeCanBeAssignedRule : IBusinessRule
{
    private readonly DisputeStatus _status;
    public DisputeCanBeAssignedRule(DisputeStatus status) => _status = status;
    public bool IsBroken() => _status.Value == "Resolved" || _status.Value == "Rejected";
    public string Message => "Cannot assign a closed dispute.";
}

public class DisputeCanBeResolvedRule : IBusinessRule
{
    private readonly DisputeStatus _status;
    public DisputeCanBeResolvedRule(DisputeStatus status) => _status = status;
    public bool IsBroken() => _status.Value == "Resolved" || _status.Value == "Rejected";
    public string Message => "Dispute is already closed.";
}

public class DisputeCanBeEscalatedRule : IBusinessRule
{
    private readonly DisputeStatus _status;
    public DisputeCanBeEscalatedRule(DisputeStatus status) => _status = status;
    public bool IsBroken() => _status.Value != "Opened" && _status.Value != "InReview";
    public string Message => "Dispute cannot be escalated in current status.";
}

public class DisputeCanBeRejectedRule : IBusinessRule
{
    private readonly DisputeStatus _status;
    public DisputeCanBeRejectedRule(DisputeStatus status) => _status = status;
    public bool IsBroken() => _status.Value == "Resolved" || _status.Value == "Rejected";
    public string Message => "Dispute is already closed.";
}

public class DisputeCanBeReopenedRule : IBusinessRule
{
    private readonly DisputeStatus _status;
    private readonly DateTime? _resolvedAt;
    
    public DisputeCanBeReopenedRule(DisputeStatus status, DateTime? resolvedAt)
    {
        _status = status;
        _resolvedAt = resolvedAt;
    }
    
    public bool IsBroken()
    {
        if (_status.Value != "Resolved" && _status.Value != "Rejected") return true; 
        
        if (_resolvedAt == null) return true;
        
        var isRecent = (DateTime.UtcNow - _resolvedAt.Value).TotalDays <= 7;
        return !isRecent;
    }
    public string Message => "Disputes can only be reopened within 7 days of resolution.";
}
