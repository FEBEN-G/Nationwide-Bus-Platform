using Fraud.Domain.Aggregates;
using Fraud.Domain.Entities;

namespace Fraud.Domain.Interfaces.IRepositories;

public interface IFraudAlertRepository
{
    Task<FraudAlert?> GetByIdAsync(Guid id);
    Task AddAsync(FraudAlert alert);
    Task UpdateAsync(FraudAlert alert);
}

public interface IFraudPatternRepository
{
    Task<IEnumerable<FraudPattern>> GetActivePatternsAsync();
    Task AddAsync(FraudPattern pattern);
}
