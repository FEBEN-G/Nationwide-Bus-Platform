using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Support.Domain.Aggregates;

namespace Support.Infrastructure.Persistence.Configurations;

public class DisputeConfiguration : IEntityTypeConfiguration<Dispute>
{
    public void Configure(EntityTypeBuilder<Dispute> builder)
    {
        builder.HasKey(x => x.Id);

        builder.OwnsOne(x => x.Reason, r =>
        {
            r.Property(v => v.Value).HasColumnName("Reason");
        });

        builder.OwnsOne(x => x.Status, s =>
        {
            s.Property(v => v.Value).HasColumnName("Status");
        });
        
        builder.HasMany(x => x.Messages)
            .WithOne()
            .HasForeignKey(x => x.DisputeId);

        builder.Ignore(x => x.DomainEvents);
    }
}
