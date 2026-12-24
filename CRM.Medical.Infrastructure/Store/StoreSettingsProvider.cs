using CRM.Medical.Domain.Entities.Store;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.Store;

/// <summary>Loads the single store settings row, creating it with safe defaults on first use.</summary>
public sealed class StoreSettingsProvider(MedicalDbContext db)
{
    public async Task<StoreSetting> GetOrCreateSettingsAsync(CancellationToken cancellationToken)
    {
        var settings = await db.StoreSettings.FirstOrDefaultAsync(cancellationToken);
        if (settings is not null)
            return settings;

        settings = new StoreSetting
        {
            AnnouncementHeader = string.Empty,
            ServiceTitle = string.Empty,
            ServiceDescription = string.Empty,
            DeliveryFee = 0,
            DeliveryDurationText = string.Empty,
            CashOnDeliveryEnabled = true,
            OnlinePaymentEnabled = false
        };
        db.StoreSettings.Add(settings);
        await db.SaveChangesAsync(cancellationToken);
        return settings;
    }
}
