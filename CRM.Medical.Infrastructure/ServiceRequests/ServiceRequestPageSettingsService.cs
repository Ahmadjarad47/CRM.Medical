using CRM.Medical.Application.Authorization;
using CRM.Medical.Application.Exceptions;
using CRM.Medical.Application.Features.ServiceRequests.CQRS;
using CRM.Medical.Application.Features.ServiceRequests.DTOs;
using CRM.Medical.Application.Features.ServiceRequests.Services;
using CRM.Medical.Domain.Entities.ServiceRequests;
using CRM.Medical.Domain.Enums;
using CRM.Medical.Infrastructure.Common;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.ServiceRequests;

public sealed class ServiceRequestPageSettingsService(
    MedicalDbContext db,
    IAccessPolicyEvaluator accessPolicyEvaluator) : IServiceRequestPageSettingsService
{
    public async Task<ServiceRequestPageSettingDto> GetPublicByTypeAsync(
        ServiceRequestPageType pageType,
        CancellationToken cancellationToken)
    {
        var setting = await GetOrCreatePageSettingAsync(pageType, cancellationToken);
        if (!setting.IsActive)
            throw new ApplicationNotFoundException($"Service request page '{pageType}' was not found.");

        return ServiceRequestMapping.MapPageSetting(setting);
    }

    public async Task<IReadOnlyList<ServiceRequestPageSettingDto>> ListAsync(CancellationToken cancellationToken)
    {
        await EnsureDefaultPageSettingsAsync(cancellationToken);
        var query = await accessPolicyEvaluator.ApplyAsync(
            db.ServiceRequestPageSettings.AsNoTracking(),
            "service_request_page_settings",
            "read",
            cancellationToken);

        return await query.OrderBy(s => s.PageType)
            .Select(s => ServiceRequestMapping.MapPageSetting(s))
            .ToListAsync(cancellationToken);
    }

    public async Task<ServiceRequestPageSettingDto> UpdateAsync(UpdateServiceRequestPageSettingCommand command, CancellationToken cancellationToken)
    {
        var setting = await db.ServiceRequestPageSettings.FirstOrDefaultAsync(s => s.Id == command.Id, cancellationToken)
            ?? throw new ApplicationNotFoundException($"Service request page setting '{command.Id}' was not found.");

        await accessPolicyEvaluator.RequireAccessAsync(setting, "service_request_page_settings", "update", "resource", cancellationToken);
        setting.AnnouncementTextAr = InputGuard.Required(command.AnnouncementTextAr, "Arabic announcement text");
        setting.AnnouncementTextEn = InputGuard.Required(command.AnnouncementTextEn, "English announcement text");
        setting.TitleAr = InputGuard.Required(command.TitleAr, "Arabic title");
        setting.TitleEn = InputGuard.Required(command.TitleEn, "English title");
        setting.DescriptionAr = InputGuard.Required(command.DescriptionAr, "Arabic description");
        setting.DescriptionEn = InputGuard.Required(command.DescriptionEn, "English description");
        setting.IsActive = command.IsActive;

        await db.SaveChangesAsync(cancellationToken);
        return ServiceRequestMapping.MapPageSetting(setting);
    }

    private async Task<ServiceRequestPageSetting> GetOrCreatePageSettingAsync(
        ServiceRequestPageType pageType,
        CancellationToken cancellationToken)
    {
        var setting = await db.ServiceRequestPageSettings.FirstOrDefaultAsync(s => s.PageType == pageType, cancellationToken);
        if (setting is not null)
            return setting;

        setting = new ServiceRequestPageSetting
        {
            PageType = pageType,
            AnnouncementTextAr = string.Empty,
            AnnouncementTextEn = string.Empty,
            TitleAr = string.Empty,
            TitleEn = string.Empty,
            DescriptionAr = string.Empty,
            DescriptionEn = string.Empty,
            IsActive = true
        };
        db.ServiceRequestPageSettings.Add(setting);
        await db.SaveChangesAsync(cancellationToken);
        return setting;
    }

    private async Task EnsureDefaultPageSettingsAsync(CancellationToken cancellationToken)
    {
        foreach (var pageType in Enum.GetValues<ServiceRequestPageType>())
            await GetOrCreatePageSettingAsync(pageType, cancellationToken);
    }
}
