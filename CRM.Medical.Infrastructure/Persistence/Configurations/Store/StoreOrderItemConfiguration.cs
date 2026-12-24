using CRM.Medical.Domain.Entities.Store;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CRM.Medical.Infrastructure.Persistence.Configurations;

public sealed class StoreOrderItemConfiguration : IEntityTypeConfiguration<StoreOrderItem>
{
    public void Configure(EntityTypeBuilder<StoreOrderItem> builder)
    {
        builder.ToTable("store_order_items");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).UseIdentityByDefaultColumn();
        builder.Property(e => e.ProductNameSnapshot).IsRequired().HasMaxLength(500);
        builder.Property(e => e.SaleUnitSnapshot).IsRequired().HasMaxLength(100);
        builder.Property(e => e.ImageSnapshot).IsRequired().HasMaxLength(2048);
        builder.Property(e => e.UnitPriceSnapshot).IsRequired().HasPrecision(18, 2);
        builder.Property(e => e.DiscountPriceSnapshot).HasPrecision(18, 2);
        builder.Property(e => e.LineTotal).IsRequired().HasPrecision(18, 2);
        builder.ConfigureAuditColumns();

        builder.HasOne(e => e.StoreOrder)
            .WithMany(e => e.Items)
            .HasForeignKey(e => e.StoreOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.Product)
            .WithMany()
            .HasForeignKey(e => e.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => e.StoreOrderId);
        builder.HasIndex(e => e.ProductId);
    }
}
