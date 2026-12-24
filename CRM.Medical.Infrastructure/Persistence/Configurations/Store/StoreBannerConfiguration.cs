using CRM.Medical.Domain.Entities.Store;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CRM.Medical.Infrastructure.Persistence.Configurations;

public sealed class StoreBannerConfiguration : IEntityTypeConfiguration<StoreBanner>
{
    public void Configure(EntityTypeBuilder<StoreBanner> builder)
    {
        builder.ToTable("store_banners");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).UseIdentityByDefaultColumn();
        builder.Property(e => e.Title).IsRequired().HasMaxLength(300);
        builder.Property(e => e.ImageUrl).IsRequired().HasMaxLength(2048);
        builder.Property(e => e.LinkUrl).HasMaxLength(2048);
        builder.Property(e => e.Location).IsRequired().HasMaxLength(100);
        builder.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);
        builder.ConfigureAuditColumns();

        builder.HasOne(e => e.Category)
            .WithMany(e => e.Banners)
            .HasForeignKey(e => e.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => e.Location);
        builder.HasIndex(e => e.CategoryId);
        builder.HasIndex(e => e.IsActive);
        builder.HasIndex(e => e.DisplayOrder);
    }
}
