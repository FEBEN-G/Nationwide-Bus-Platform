using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Entities;
using Payment.Domain.ValueObjects;

namespace Payment.Infrastructure.Persistence.Configurations;

public class RefundRequestConfiguration : IEntityTypeConfiguration<RefundRequest>
{
    public void Configure(EntityTypeBuilder<RefundRequest> builder)
    {
        builder.ToTable("RefundRequests");

        builder.HasKey(x => x.Id);

        builder.OwnsOne(x => x.Amount, a =>
        {
            a.Property(p => p.Amount).HasColumnName("Amount");
            a.Property(p => p.Currency).HasColumnName("Currency");
        });

        builder.OwnsOne(x => x.Status, s =>
        {
            s.Property(p => p.Value).HasColumnName("Status").IsRequired();
        });

        builder.Property(x => x.Reason).IsRequired();
    }
}
