using CRM.Medical.Domain.Entities.Store;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CRM.Medical.Infrastructure.Persistence.Configurations;

public sealed class PaymentTransactionConfiguration : IEntityTypeConfiguration<PaymentTransaction>
{
    public void Configure(EntityTypeBuilder<PaymentTransaction> builder)
    {
        builder.ToTable("store_payment_transactions");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).UseIdentityByDefaultColumn();
        builder.Property(e => e.PaymentMethod).HasConversion<string>().HasMaxLength(50).IsRequired();
        builder.Property(e => e.Status).HasConversion<string>().HasMaxLength(50).IsRequired();
        builder.Property(e => e.Amount).IsRequired().HasPrecision(18, 2);
        builder.Property(e => e.Provider).HasMaxLength(100);
        builder.Property(e => e.ProviderTransactionId).HasMaxLength(256);
        builder.ConfigureAuditColumns();

        builder.HasOne(e => e.StoreOrder)
            .WithMany(e => e.PaymentTransactions)
            .HasForeignKey(e => e.StoreOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(e => e.StoreOrderId);
        builder.HasIndex(e => e.ProviderTransactionId);
    }
}
