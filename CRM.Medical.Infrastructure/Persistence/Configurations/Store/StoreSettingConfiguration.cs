using CRM.Medical.Domain.Entities.Store;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CRM.Medical.Infrastructure.Persistence.Configurations;

public sealed class StoreSettingConfiguration : IEntityTypeConfiguration<StoreSetting>
{
    public void Configure(EntityTypeBuilder<StoreSetting> builder)
    {
        builder.ToTable("store_settings");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).UseIdentityByDefaultColumn();
        builder.Property(e => e.AnnouncementHeader).IsRequired().HasMaxLength(500);
        builder.Property(e => e.ServiceTitle).IsRequired().HasMaxLength(500);
        builder.Property(e => e.ServiceDescription).IsRequired().HasMaxLength(4000);
        builder.Property(e => e.DeliveryFee).IsRequired().HasPrecision(18, 2);
        builder.Property(e => e.DeliveryDurationText).IsRequired().HasMaxLength(500);
        builder.Property(e => e.CashOnDeliveryEnabled).IsRequired().HasDefaultValue(true);
        builder.Property(e => e.OnlinePaymentEnabled).IsRequired().HasDefaultValue(false);
        builder.ConfigureAuditColumns();
    }
}
