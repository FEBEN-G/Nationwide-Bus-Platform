using CustomerExperience.Domain.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CustomerExperience.Infrastructure.Persistence.Configurations;

public class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.HasKey(x => x.Id);

        builder.OwnsOne(x => x.Rating, r =>
        {
            r.Property(v => v.Value).HasColumnName("Rating");
        });

        builder.OwnsOne(x => x.Status, s =>
        {
            s.Property(v => v.Value).HasColumnName("Status");
        });

        builder.Property(x => x.Comment).HasMaxLength(1000).IsRequired();
        
        builder.Ignore(x => x.DomainEvents);
    }
}
