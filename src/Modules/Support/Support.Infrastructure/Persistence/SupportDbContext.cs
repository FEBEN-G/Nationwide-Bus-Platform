using BusPlatform.Shared.Infrastructure.Outbox;
using BusPlatform.Shared.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;
using Support.Domain.Aggregates;
using Support.Domain.Entities;

namespace Support.Infrastructure.Persistence;

public class SupportDbContext : DbContext
{
    public SupportDbContext(DbContextOptions<SupportDbContext> options) : base(options) { }

    public DbSet<Dispute> Disputes { get; set; }
    public DbSet<DisputeMessage> DisputeMessages { get; set; }
    public DbSet<OutboxMessage> OutboxMessages { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SupportDbContext).Assembly);
        modelBuilder.ApplyConfiguration(new OutboxMessageConfiguration());
        base.OnModelCreating(modelBuilder);
        
    }
}
