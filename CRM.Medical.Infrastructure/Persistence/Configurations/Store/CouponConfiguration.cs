using CRM.Medical.Domain.Entities.Store;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CRM.Medical.Infrastructure.Persistence.Configurations;

public sealed class CouponConfiguration : IEntityTypeConfiguration<Coupon>
{
    public void Configure(EntityTypeBuilder<Coupon> builder)
    {
        builder.ToTable("store_coupons");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).UseIdentityByDefaultColumn();
        builder.Property(e => e.Code).IsRequired().HasMaxLength(64);
        builder.Property(e => e.DiscountType).HasConversion<string>().HasMaxLength(50).IsRequired();
        builder.Property(e => e.Amount).IsRequired().HasPrecision(18, 2);
        builder.Property(e => e.MinimumSubtotal).HasPrecision(18, 2);
        builder.Property(e => e.MaximumDiscountAmount).HasPrecision(18, 2);
        builder.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);
        builder.ConfigureAuditColumns();

        builder.HasIndex(e => e.Code).IsUnique();
        builder.HasIndex(e => e.IsActive);
        builder.HasIndex(e => e.ExpiresAt);
    }
}
