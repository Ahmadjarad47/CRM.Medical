using CRM.Medical.Domain.Entities.Store;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CRM.Medical.Infrastructure.Persistence.Configurations;

public sealed class StoreSliderProductConfiguration : IEntityTypeConfiguration<StoreSliderProduct>
{
    public void Configure(EntityTypeBuilder<StoreSliderProduct> builder)
    {
        builder.ToTable("store_slider_products");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).UseIdentityByDefaultColumn();

        builder.HasOne(e => e.StoreSlider)
            .WithMany(e => e.Products)
            .HasForeignKey(e => e.StoreSliderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.Product)
            .WithMany(e => e.SliderProducts)
            .HasForeignKey(e => e.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => new { e.StoreSliderId, e.ProductId }).IsUnique();
        builder.HasIndex(e => e.DisplayOrder);
    }
}
