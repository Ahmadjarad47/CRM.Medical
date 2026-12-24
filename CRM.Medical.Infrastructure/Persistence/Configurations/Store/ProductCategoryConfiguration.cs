using CRM.Medical.Domain.Entities.Store;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CRM.Medical.Infrastructure.Persistence.Configurations;

public sealed class ProductCategoryConfiguration : IEntityTypeConfiguration<ProductCategory>
{
    public void Configure(EntityTypeBuilder<ProductCategory> builder)
    {
        builder.ToTable("store_product_categories");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).UseIdentityByDefaultColumn();
        builder.Property(e => e.NameAr).IsRequired().HasMaxLength(500);
        builder.Property(e => e.NameEn).IsRequired().HasMaxLength(500);
        builder.Property(e => e.Description).HasMaxLength(4000);
        builder.Property(e => e.ImageUrl).HasMaxLength(2048);
        builder.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);
        builder.ConfigureAuditColumns();

        builder.HasOne(e => e.ParentCategory)
            .WithMany(e => e.Subcategories)
            .HasForeignKey(e => e.ParentCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => e.ParentCategoryId);
        builder.HasIndex(e => e.IsActive);
        builder.HasIndex(e => e.DisplayOrder);
    }
}
