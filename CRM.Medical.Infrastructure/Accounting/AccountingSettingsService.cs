using CRM.Medical.Application.Authorization;
using CRM.Medical.Application.Features.Accounting.CQRS;
using CRM.Medical.Application.Features.Accounting.DTOs;
using CRM.Medical.Application.Features.Accounting.Services;
using CRM.Medical.Infrastructure.Common;
using CRM.Medical.Infrastructure.Persistence;

namespace CRM.Medical.Infrastructure.Accounting;

public sealed class AccountingSettingsService(
    MedicalDbContext db,
    IAccessPolicyEvaluator accessPolicyEvaluator,
    AccountingSettingsProvider settingsProvider) : IAccountingSettingsService
{
    public async Task<AccountingPageSettingDto> GetSettingsAsync(CancellationToken cancellationToken)
    {
        var settings = await settingsProvider.GetOrCreateSettingsAsync(cancellationToken);
        await accessPolicyEvaluator.RequireAccessAsync(settings, "accounting_page_settings", "read", "accounting resource", cancellationToken);
        return AccountingMapping.MapSettings(settings);
    }

    public async Task<AccountingPageSettingDto> UpdateSettingsAsync(UpdateAccountingSettingsCommand command, CancellationToken cancellationToken)
    {
        var settings = await settingsProvider.GetOrCreateSettingsAsync(cancellationToken);
        await accessPolicyEvaluator.RequireAccessAsync(settings, "accounting_page_settings", "update", "accounting resource", cancellationToken);
        settings.AnnouncementTextAr = command.AnnouncementTextAr.Trim();
        settings.AnnouncementTextEn = command.AnnouncementTextEn.Trim();
        settings.TitleAr = command.TitleAr.Trim();
        settings.TitleEn = command.TitleEn.Trim();
        settings.DescriptionAr = command.DescriptionAr.Trim();
        settings.DescriptionEn = command.DescriptionEn.Trim();
        settings.IsActive = command.IsActive;

        await db.SaveChangesAsync(cancellationToken);
        return AccountingMapping.MapSettings(settings);
    }
}
