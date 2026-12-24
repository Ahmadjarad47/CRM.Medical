using CRM.Medical.Application.Features.Store.DTOs;

namespace CRM.Medical.Application.Features.Store.Services;

public interface IStoreSettingsService
{
    Task<StoreSettingDto> GetAsync(CancellationToken cancellationToken);
    Task<StoreSettingDto> UpdateAsync(StoreSettingDto request, CancellationToken cancellationToken);
}
