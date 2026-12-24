using CRM.Medical.Application.Features.ServiceRequests.CQRS;
using CRM.Medical.Application.Features.ServiceRequests.DTOs;
using CRM.Medical.Domain.Enums;

namespace CRM.Medical.Application.Features.ServiceRequests.Services;

public interface IServiceRequestPageSettingsService
{
    Task<ServiceRequestPageSettingDto> GetPublicByTypeAsync(ServiceRequestPageType pageType, CancellationToken cancellationToken);
    Task<IReadOnlyList<ServiceRequestPageSettingDto>> ListAsync(CancellationToken cancellationToken);
    Task<ServiceRequestPageSettingDto> UpdateAsync(UpdateServiceRequestPageSettingCommand command, CancellationToken cancellationToken);
}
