using CRM.Medical.Application.Features.ServiceRequests.DTOs;
using CRM.Medical.Application.Features.ServiceRequests.Services;
using MediatR;

namespace CRM.Medical.Application.Features.ServiceRequests.CQRS;

public sealed class GetServiceRequestPageSettingQueryHandler(IServiceRequestPageSettingsService service) : IRequestHandler<GetServiceRequestPageSettingQuery, ServiceRequestPageSettingDto>
{
    public Task<ServiceRequestPageSettingDto> Handle(GetServiceRequestPageSettingQuery request, CancellationToken cancellationToken) =>
        service.GetPublicByTypeAsync(request.PageType, cancellationToken);
}
