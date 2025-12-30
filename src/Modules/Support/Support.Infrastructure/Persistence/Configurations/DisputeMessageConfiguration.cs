using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Support.Domain.Entities;

namespace Support.Infrastructure.Persistence.Configurations;

public class DisputeMessageConfiguration : IEntityTypeConfiguration<DisputeMessage>
{
    public void Configure(EntityTypeBuilder<DisputeMessage> builder)
    {
        builder.HasKey(x => x.Id);

        builder.OwnsOne(x => x.SenderRole, s =>
        {
            s.Property(v => v.Value).HasColumnName("SenderRole");
        });
        
        builder.Property(x => x.MessageText).HasMaxLength(2000).IsRequired();

        builder.Ignore(x => x.DomainEvents);
    }
}
