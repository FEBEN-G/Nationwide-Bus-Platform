using BusPlatform.Shared.Domain.Common;

namespace Fraud.Domain.Entities;

public class FraudPattern : BaseEntity
{
    public string Name { get; private set; }
    public string Description { get; private set; }
    public string RuleExpression { get; private set; } // Simplified rule logic
    public bool IsActive { get; private set; }
    public decimal RiskWeight { get; private set; }

    private FraudPattern() { }

    public FraudPattern(string name, string description, string ruleExpression, decimal riskWeight)
    {
        Id = Guid.NewGuid();
        Name = name;
        Description = description;
        RuleExpression = ruleExpression;
        RiskWeight = riskWeight;
        IsActive = true;
    }

    public void Deactivate() => IsActive = false;
    public void Activate() => IsActive = true;
}
