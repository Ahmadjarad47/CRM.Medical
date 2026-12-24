using CRM.Medical.Application.Authorization;
using CRM.Medical.Application.Exceptions;
using CRM.Medical.Application.Features.Store.DTOs;
using CRM.Medical.Application.Features.Store.Services;
using CRM.Medical.Domain.Entities.Store;
using CRM.Medical.Infrastructure.Common;
using CRM.Medical.Infrastructure.Persistence;
using CRM.Medical.Infrastructure.Store.Mapping;

namespace CRM.Medical.Infrastructure.Store;

public sealed class StoreSettingsService(
    MedicalDbContext db,
    IAccessPolicyEvaluator accessPolicyEvaluator,
    StoreSettingsProvider settingsProvider) : IStoreSettingsService
{
    private const string Resource = "store_settings";

    public async Task<StoreSettingDto> GetAsync(CancellationToken cancellationToken)
    {
        var settings = await settingsProvider.GetOrCreateSettingsAsync(cancellationToken);
        await RequireAccessAsync(settings, "read", cancellationToken);
        return StoreCatalogMapping.MapSetting(settings);
    }

    public async Task<StoreSettingDto> UpdateAsync(StoreSettingDto request, CancellationToken cancellationToken)
    {
        if (request.DeliveryFee < 0)
            throw new ApplicationBadRequestException("Delivery fee cannot be negative.");

        var settings = await settingsProvider.GetOrCreateSettingsAsync(cancellationToken);
        await RequireAccessAsync(settings, "update", cancellationToken);

        settings.AnnouncementHeader = request.AnnouncementHeader.Trim();
        settings.ServiceTitle = request.ServiceTitle.Trim();
        settings.ServiceDescription = request.ServiceDescription.Trim();
        settings.DeliveryFee = request.DeliveryFee;
        settings.DeliveryDurationText = request.DeliveryDurationText.Trim();
        settings.CashOnDeliveryEnabled = request.CashOnDeliveryEnabled;
        settings.OnlinePaymentEnabled = request.OnlinePaymentEnabled;

        await db.SaveChangesAsync(cancellationToken);
        return StoreCatalogMapping.MapSetting(settings);
    }

    private Task RequireAccessAsync(StoreSetting settings, string action, CancellationToken cancellationToken) =>
        accessPolicyEvaluator.RequireAccessAsync(settings, Resource, action, "store resource", cancellationToken);
}
