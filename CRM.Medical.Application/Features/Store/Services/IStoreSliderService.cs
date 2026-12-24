using CRM.Medical.Application.Features.Store.Commands.SaveStoreSlider;
using CRM.Medical.Application.Features.Store.DTOs;

namespace CRM.Medical.Application.Features.Store.Services;

public interface IStoreSliderService
{
    Task<IReadOnlyList<StoreSliderDto>> ListAsync(CancellationToken cancellationToken);
    Task<StoreSliderDto> CreateAsync(SaveStoreSliderCommand command, CancellationToken cancellationToken);
    Task<StoreSliderDto> UpdateAsync(int id, SaveStoreSliderCommand command, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
