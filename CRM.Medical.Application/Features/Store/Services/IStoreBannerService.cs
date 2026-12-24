using CRM.Medical.Application.Features.Store.Commands.SaveStoreBanner;
using CRM.Medical.Application.Features.Store.DTOs;

namespace CRM.Medical.Application.Features.Store.Services;

public interface IStoreBannerService
{
    Task<IReadOnlyList<StoreBannerDto>> ListAsync(CancellationToken cancellationToken);
    Task<StoreBannerDto> CreateAsync(SaveStoreBannerCommand command, CancellationToken cancellationToken);
    Task<StoreBannerDto> UpdateAsync(int id, SaveStoreBannerCommand command, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
