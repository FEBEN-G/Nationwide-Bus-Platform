using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Aggregates;
using Payment.Domain.ValueObjects;
using Ticketing.Domain.ValueObjects;

namespace Payment.Infrastructure.Persistence.Configurations;

public class PaymentTransactionConfiguration : IEntityTypeConfiguration<PaymentTransaction>
{
    public void Configure(EntityTypeBuilder<PaymentTransaction> builder)
    {
        builder.ToTable("PaymentTransactions");

        builder.HasKey(x => x.Id);

        builder.OwnsOne(x => x.Amount, a =>
        {
            a.Property(p => p.Amount).HasColumnName("Amount");
            a.Property(p => p.Currency).HasColumnName("Currency");
        });

        builder.OwnsOne(x => x.RefundedAmount, a =>
        {
            a.Property(p => p.Amount).HasColumnName("RefundedAmount");
            a.Property(p => p.Currency).HasColumnName("RefundedCurrency");
        });

        builder.OwnsOne(x => x.PaymentMethod, pm =>
        {
            pm.Property(p => p.Method).HasColumnName("PaymentMethod");
            pm.Property(p => p.Provider).HasColumnName("PaymentProvider");
            pm.Property(p => p.LastFourDigits).HasColumnName("LastFourDigits");
            pm.Property(p => p.ExpiryDate).HasColumnName("ExpiryDate");
            pm.Property(p => p.IsSaved).HasColumnName("IsSaved");
        });

        builder.OwnsOne(x => x.Status, s =>
        {
            s.Property(p => p.Value).HasColumnName("Status").IsRequired();
        });

        builder.HasMany(x => x.RefundRequests)
            .WithOne()
            .HasForeignKey(x => x.PaymentTransactionId);

        builder.Ignore(x => x.DomainEvents); // Domain events handled separately
    }
}
