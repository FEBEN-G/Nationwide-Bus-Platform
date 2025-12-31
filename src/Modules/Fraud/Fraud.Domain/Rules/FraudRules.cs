using BusPlatform.Shared.Domain.Common;
using Fraud.Domain.ValueObjects;

namespace Fraud.Domain.Rules;

public class ConfidenceScoreMustBeValidRule : IBusinessRule
{
    private readonly decimal _score;
    public ConfidenceScoreMustBeValidRule(decimal score) => _score = score;
    public bool IsBroken() => _score < 0 || _score > 100;
    public string Message => "Confidence score must be between 0 and 100.";
}

public class AlertDescriptionRequiredRule : IBusinessRule
{
    private readonly string _description;
    public AlertDescriptionRequiredRule(string description) => _description = description;
    public bool IsBroken() => string.IsNullOrWhiteSpace(_description);
    public string Message => "Alert description is required.";
}

public class AlertCanBeInvestigatedRule : IBusinessRule
{
    private readonly AlertStatus _status;
    public AlertCanBeInvestigatedRule(AlertStatus status) => _status = status;
    public bool IsBroken() => _status.Value != "Active";
    public string Message => "Only active alerts can be investigated.";
}

public class AlertCanBeResolvedRule : IBusinessRule
{
    private readonly AlertStatus _status;
    public AlertCanBeResolvedRule(AlertStatus status) => _status = status;
    public bool IsBroken() => _status.Value == "Resolved" || _status.Value == "FalsePositive";
    public string Message => "Alert is already resolved.";
}
