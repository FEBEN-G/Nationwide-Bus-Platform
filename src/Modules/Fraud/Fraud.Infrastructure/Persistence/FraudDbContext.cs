using Microsoft.EntityFrameworkCore;
using Fraud.Domain.Aggregates;
using Fraud.Domain.Entities;
using Fraud.Domain.ValueObjects;

namespace Fraud.Infrastructure.Persistence;

public class FraudDbContext : DbContext
{
    public FraudDbContext(DbContextOptions<FraudDbContext> options) : base(options) { }

    public DbSet<FraudAlert> FraudAlerts => Set<FraudAlert>();
    public DbSet<FraudPattern> FraudPatterns => Set<FraudPattern>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<FraudAlert>(builder =>
        {
            builder.ToTable("FraudAlerts");
            builder.HasKey(x => x.Id);
            builder.OwnsOne(x => x.AlertType);
            builder.OwnsOne(x => x.Severity);
            builder.OwnsOne(x => x.Status);
            
            // Dictionary mapping for Features
            builder.Property(x => x.Features)
                   .HasConversion(
                       v => System.Text.Json.JsonSerializer.Serialize(v, (System.Text.Json.JsonSerializerOptions?)null),
                       v => System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, decimal>>(v, (System.Text.Json.JsonSerializerOptions?)null) ?? new Dictionary<string, decimal>()
                   );
        });

        modelBuilder.Entity<FraudPattern>(builder =>
        {
            builder.ToTable("FraudPatterns");
            builder.HasKey(x => x.Id);
        });
    }
}
