using CRM.Medical.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CRM.Medical.Infrastructure.Persistence.Configurations;

public sealed class SpecialAccountTransactionConfiguration : IEntityTypeConfiguration<SpecialAccountTransaction>
{
    public void Configure(EntityTypeBuilder<SpecialAccountTransaction> builder)
    {
        builder.ToTable("special_account_transactions");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).UseIdentityByDefaultColumn();
        builder.Property(x => x.UserId).IsRequired().HasMaxLength(450);
        builder.Property(x => x.Type).IsRequired().HasMaxLength(20);
        builder.Property(x => x.Date).IsRequired();
        builder.Property(x => x.Amount).HasPrecision(18, 2);
        builder.Property(x => x.Category).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Note).HasMaxLength(2000);
        builder.ConfigureAuditColumns();
        builder.HasIndex(x => new { x.UserId, x.Date });
        builder.HasOne<User>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class SpecialAccountTaskConfiguration : IEntityTypeConfiguration<SpecialAccountTask>
{
    public void Configure(EntityTypeBuilder<SpecialAccountTask> builder)
    {
        builder.ToTable("special_account_tasks");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).UseIdentityByDefaultColumn();
        builder.Property(x => x.UserId).IsRequired().HasMaxLength(450);
        builder.Property(x => x.Title).IsRequired().HasMaxLength(300);
        builder.Property(x => x.Description).HasMaxLength(4000);
        builder.ConfigureAuditColumns();
        builder.HasIndex(x => new { x.UserId, x.DueDate });
        builder.HasOne<User>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class UserAddressConfiguration : IEntityTypeConfiguration<UserAddress>
{
    public void Configure(EntityTypeBuilder<UserAddress> builder)
    {
        builder.ToTable("user_addresses");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).UseIdentityByDefaultColumn();
        builder.Property(x => x.UserId).IsRequired().HasMaxLength(450);
        builder.Property(x => x.Label).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Address).IsRequired().HasMaxLength(1000);
        builder.ConfigureAuditColumns();
        builder.HasIndex(x => new { x.UserId, x.IsDefault });
        builder.HasOne<User>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.ToTable(t => t.HasCheckConstraint("CK_UserAddress_Latitude", "\"Latitude\" >= -90 AND \"Latitude\" <= 90"));
        builder.ToTable(t => t.HasCheckConstraint("CK_UserAddress_Longitude", "\"Longitude\" >= -180 AND \"Longitude\" <= 180"));
    }
}

public sealed class UserSubscriptionConfiguration : IEntityTypeConfiguration<UserSubscription>
{
    public void Configure(EntityTypeBuilder<UserSubscription> builder)
    {
        builder.ToTable("user_subscriptions");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).UseIdentityByDefaultColumn();
        builder.Property(x => x.UserId).IsRequired().HasMaxLength(450);
        builder.ConfigureAuditColumns();
        builder.HasIndex(x => new { x.UserId, x.IsActive });
        builder.HasOne<User>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.SubscriptionPackage).WithMany().HasForeignKey(x => x.SubscriptionPackageId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class ContactSettingConfiguration : IEntityTypeConfiguration<ContactSetting>
{
    public void Configure(EntityTypeBuilder<ContactSetting> builder)
    {
        builder.ToTable("contact_settings");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).UseIdentityByDefaultColumn();
        builder.Property(x => x.Phone).HasMaxLength(100);
        builder.Property(x => x.Email).HasMaxLength(320);
        builder.Property(x => x.Address).HasMaxLength(1000);
        builder.Property(x => x.Whatsapp).HasMaxLength(200);
        builder.Property(x => x.Facebook).HasMaxLength(500);
        builder.Property(x => x.Instagram).HasMaxLength(500);
        builder.Property(x => x.Twitter).HasMaxLength(500);
        builder.ConfigureAuditColumns();
    }
}

public sealed class ContactMessageConfiguration : IEntityTypeConfiguration<ContactMessage>
{
    public void Configure(EntityTypeBuilder<ContactMessage> builder)
    {
        builder.ToTable("contact_messages");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).UseIdentityByDefaultColumn();
        builder.Property(x => x.Name).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Email).HasMaxLength(320);
        builder.Property(x => x.Phone).HasMaxLength(100);
        builder.Property(x => x.Message).IsRequired().HasMaxLength(5000);
        builder.ConfigureAuditColumns();
        builder.HasIndex(x => new { x.IsRead, x.CreatedAt });
    }
}
