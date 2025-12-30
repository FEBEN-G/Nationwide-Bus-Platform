using BusPlatform.Shared.Domain.Exceptions;

namespace BusPlatform.Shared.Domain.Common;

public interface IBusinessRule
{
    bool IsBroken();
    string Message { get; }
}

public abstract class BaseAggregateRoot : BaseEntity
{
    // Aggregate-specific invariants and business rules
    protected virtual void CheckRule(IBusinessRule rule)
    {
        if (rule.IsBroken())
        {
            throw new DomainException(rule.Message);
        }
    }
}
