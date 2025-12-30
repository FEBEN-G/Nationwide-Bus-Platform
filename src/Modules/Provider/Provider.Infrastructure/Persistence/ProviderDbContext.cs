using BusPlatform.Shared.Infrastructure.Outbox;
using BusPlatform.Shared.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;
using Provider.Domain.Aggregates;
using Provider.Domain.Entities;

namespace Provider.Infrastructure.Persistence;

public class ProviderDbContext : DbContext
{
    public ProviderDbContext(DbContextOptions<ProviderDbContext> options) : base(options) { }

    public DbSet<ProviderAggregate> Providers { get; set; }
    public DbSet<Route> Routes { get; set; }
    public DbSet<OutboxMessage> OutboxMessages { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ProviderDbContext).Assembly);
        modelBuilder.ApplyConfiguration(new OutboxMessageConfiguration());
        base.OnModelCreating(modelBuilder);
        
    }
}

// Alias for Aggregate to avoid naming conflict if needed, but here class is named ProviderAggregate
// namespace Provider.Domain.Aggregates {
//    public class ProviderAggregate : BusPlatform.Shared.Domain.Common.BaseAggregateRoot {
//         public string Name { get; private set; }
//         public string Email { get; private set; }
//         // ... simplified for db context
//         public ProviderAggregate() {}
//    }
// }
