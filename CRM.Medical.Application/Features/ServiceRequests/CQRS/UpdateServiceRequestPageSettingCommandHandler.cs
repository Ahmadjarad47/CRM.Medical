using CRM.Medical.Application.Features.ServiceRequests.DTOs;
using CRM.Medical.Application.Features.ServiceRequests.Services;
using MediatR;

namespace CRM.Medical.Application.Features.ServiceRequests.CQRS;

public sealed class UpdateServiceRequestPageSettingCommandHandler(IServiceRequestPageSettingsService service) : IRequestHandler<UpdateServiceRequestPageSettingCommand, ServiceRequestPageSettingDto>
{
    public Task<ServiceRequestPageSettingDto> Handle(UpdateServiceRequestPageSettingCommand r, CancellationToken ct) =>
        service.UpdateAsync(r, ct);
}
