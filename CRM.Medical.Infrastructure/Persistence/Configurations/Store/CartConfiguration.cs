using CRM.Medical.Domain.Entities.Store;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CRM.Medical.Infrastructure.Persistence.Configurations;

public sealed class CartConfiguration : IEntityTypeConfiguration<Cart>
{
    public void Configure(EntityTypeBuilder<Cart> builder)
    {
        builder.ToTable("store_carts");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).UseIdentityByDefaultColumn();
        builder.Property(e => e.LabClientId).IsRequired().HasMaxLength(450);
        builder.ConfigureAuditColumns();

        builder.HasOne(e => e.LabClient)
            .WithMany()
            .HasForeignKey(e => e.LabClientId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.Coupon)
            .WithMany(e => e.Carts)
            .HasForeignKey(e => e.CouponId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(e => e.LabClientId).IsUnique();
    }
}
