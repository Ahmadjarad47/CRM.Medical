using CRM.Medical.Domain.Entities.Accounting;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.Accounting;

/// <summary>Loads the single accounting page settings row, creating it empty on first use.</summary>
public sealed class AccountingSettingsProvider(MedicalDbContext db)
{
    public async Task<AccountingPageSetting> GetOrCreateSettingsAsync(CancellationToken cancellationToken)
    {
        var settings = await db.AccountingPageSettings.FirstOrDefaultAsync(cancellationToken);
        if (settings is not null)
            return settings;

        settings = new AccountingPageSetting
        {
            AnnouncementTextAr = string.Empty,
            AnnouncementTextEn = string.Empty,
            TitleAr = string.Empty,
            TitleEn = string.Empty,
            DescriptionAr = string.Empty,
            DescriptionEn = string.Empty,
            IsActive = true
        };
        db.AccountingPageSettings.Add(settings);
        await db.SaveChangesAsync(cancellationToken);
        return settings;
    }
}
