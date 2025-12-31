using Microsoft.EntityFrameworkCore;
using Tracking.Domain.Aggregates;
using Tracking.Domain.ValueObjects;

namespace Tracking.Infrastructure.Persistence;

public class TrackingDbContext : DbContext
{
    public TrackingDbContext(DbContextOptions<TrackingDbContext> options) : base(options) { }

    public DbSet<TripTracking> TripTrackings => Set<TripTracking>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TripTracking>(builder =>
        {
            builder.ToTable("TripTrackings");
            builder.HasKey(x => x.Id);
            
            builder.OwnsOne(x => x.CurrentLocation);
            builder.OwnsOne(x => x.Status);
            
            builder.OwnsMany(x => x.TrackingHistory, h =>
            {
                h.ToTable("TrackingHistory");
                h.WithOwner().HasForeignKey("TripTrackingId");
                h.OwnsOne(x => x.Location);
            });

            builder.OwnsMany(x => x.Stops, s =>
            {
                s.ToTable("TripStops");
                s.WithOwner().HasForeignKey("TripTrackingId");
                s.OwnsOne(x => x.Location);
            });
        });
    }
}
