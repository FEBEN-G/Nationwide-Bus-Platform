using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Notification.Domain.Aggregates;
using Notification.Domain.ValueObjects;
using System.Text.Json;

namespace Notification.Infrastructure.Persistence.Configurations;

public class NotificationConfiguration : IEntityTypeConfiguration<Domain.Aggregates.Notification>
{
    public void Configure(EntityTypeBuilder<Domain.Aggregates.Notification> builder)
    {
        builder.HasKey(x => x.Id);

        builder.OwnsOne(x => x.Type, t =>
        {
            t.Property(v => v.Value).HasColumnName("Type");
        });

        builder.OwnsOne(x => x.Status, s =>
        {
            s.Property(v => v.Value).HasColumnName("Status");
        });
        
        // JSON Conversion for Channels (simplification)
        builder.Property(x => x.Channels)
            .HasConversion(
                v => JsonSerializer.Serialize(v.Select(c => c.Value).ToList(), JsonSerializerOptions.Default),
                v => (JsonSerializer.Deserialize<List<string>>(v, JsonSerializerOptions.Default) ?? new List<string>())
                    .Select(s => (NotificationChannel)(typeof(NotificationChannel).GetMethod(s) != null ? typeof(NotificationChannel).GetMethod(s).Invoke(null, null) : NotificationChannel.Email()))
                    .ToList()
            );
            
        // Simplified Metadata conversion
        builder.Property(x => x.Metadata)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonSerializerOptions.Default),
                v => JsonSerializer.Deserialize<Dictionary<string, string>>(v, JsonSerializerOptions.Default)!
            );

        builder.Ignore(x => x.DomainEvents);
    }
}
