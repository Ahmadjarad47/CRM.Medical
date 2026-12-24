using CRM.Medical.Domain.Entities.Store;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CRM.Medical.Infrastructure.Persistence.Configurations;

public sealed class StoreOrderConfiguration : IEntityTypeConfiguration<StoreOrder>
{
    public void Configure(EntityTypeBuilder<StoreOrder> builder)
    {
        builder.ToTable("store_orders");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).UseIdentityByDefaultColumn();
        builder.Property(e => e.OrderNumber).IsRequired().HasMaxLength(64);
        builder.Property(e => e.LabClientId).IsRequired().HasMaxLength(450);
        builder.Property(e => e.Status).HasConversion<string>().HasMaxLength(50).IsRequired();
        builder.Property(e => e.PaymentMethod).HasConversion<string>().HasMaxLength(50).IsRequired();
        builder.Property(e => e.PaymentStatus).HasConversion<string>().HasMaxLength(50).IsRequired();
        builder.Property(e => e.Subtotal).IsRequired().HasPrecision(18, 2);
        builder.Property(e => e.DiscountAmount).IsRequired().HasPrecision(18, 2);
        builder.Property(e => e.DeliveryFee).IsRequired().HasPrecision(18, 2);
        builder.Property(e => e.Total).IsRequired().HasPrecision(18, 2);
        builder.Property(e => e.CouponCodeSnapshot).HasMaxLength(64);
        builder.Property(e => e.DeliveryDurationSnapshot).IsRequired().HasMaxLength(500);
        builder.Property(e => e.Notes).HasMaxLength(4000);
        builder.ConfigureAuditColumns();

        builder.HasOne(e => e.LabClient)
            .WithMany()
            .HasForeignKey(e => e.LabClientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Coupon)
            .WithMany(e => e.Orders)
            .HasForeignKey(e => e.CouponId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(e => e.OrderNumber).IsUnique();
        builder.HasIndex(e => e.LabClientId);
        builder.HasIndex(e => e.Status);
        builder.HasIndex(e => e.OrderedAt);
    }
}
