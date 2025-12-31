using Microsoft.EntityFrameworkCore;
using Analytics.Domain.Aggregates;
using Analytics.Domain.Entities;
using Analytics.Domain.ValueObjects;

namespace Analytics.Infrastructure.Persistence;

public class AnalyticsDbContext : DbContext
{
    public AnalyticsDbContext(DbContextOptions<AnalyticsDbContext> options) : base(options) { }

    public DbSet<AnalyticsDashboard> Dashboards => Set<AnalyticsDashboard>();
    public DbSet<Metric> Metrics => Set<Metric>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AnalyticsDashboard>(builder =>
        {
            builder.ToTable("AnalyticsDashboards");
            builder.HasKey(x => x.Id);
            builder.OwnsOne(x => x.TimeRange);
            
            builder.HasMany(x => x.Metrics)
                   .WithOne()
                   .HasForeignKey(x => x.DashboardId)
                   .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Metric>(builder =>
        {
            builder.ToTable("Metrics");
            builder.HasKey(x => x.Id);
        });
    }
}
