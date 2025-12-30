namespace Provider.Domain.Aggregates;

public class ProviderAggregate : BusPlatform.Shared.Domain.Common.BaseAggregateRoot 
{
     public string Name { get; private set; } = default!;
     public string Email { get; private set; } = default!;
     
     public ProviderAggregate() {}
}
