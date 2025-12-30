using BusPlatform.Shared.Infrastructure.Outbox;
using BusPlatform.Shared.Infrastructure.Persistence.Configurations;
using CustomerExperience.Domain.Aggregates;
using Microsoft.EntityFrameworkCore;

namespace CustomerExperience.Infrastructure.Persistence;

public class CustomerExperienceDbContext : DbContext
{
    public CustomerExperienceDbContext(DbContextOptions<CustomerExperienceDbContext> options) : base(options) { }

    public DbSet<Review> Reviews { get; set; }
    public DbSet<OutboxMessage> OutboxMessages { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CustomerExperienceDbContext).Assembly);
        modelBuilder.ApplyConfiguration(new OutboxMessageConfiguration());
        base.OnModelCreating(modelBuilder);
        
    }
}
