using CRM.Medical.Application.Features.ServiceRequests.DTOs;
using CRM.Medical.Application.Features.ServiceRequests.Services;
using MediatR;

namespace CRM.Medical.Application.Features.ServiceRequests.CQRS;

public sealed class ListServiceRequestPageSettingsQueryHandler(IServiceRequestPageSettingsService service) : IRequestHandler<ListServiceRequestPageSettingsQuery, IReadOnlyList<ServiceRequestPageSettingDto>>
{
    public Task<IReadOnlyList<ServiceRequestPageSettingDto>> Handle(ListServiceRequestPageSettingsQuery request, CancellationToken cancellationToken) =>
        service.ListAsync(cancellationToken);
}
