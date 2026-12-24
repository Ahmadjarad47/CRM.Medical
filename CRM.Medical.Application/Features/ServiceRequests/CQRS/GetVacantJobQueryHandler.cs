using CRM.Medical.Application.Features.ServiceRequests.DTOs;
using CRM.Medical.Application.Features.ServiceRequests.Services;
using MediatR;

namespace CRM.Medical.Application.Features.ServiceRequests.CQRS;

public sealed class GetVacantJobQueryHandler(IVacantJobsService service) : IRequestHandler<GetVacantJobQuery, VacantJobDto>
{
    public Task<VacantJobDto> Handle(GetVacantJobQuery request, CancellationToken cancellationToken) =>
        service.GetByIdAsync(request.Id, request.IncludeInactive, cancellationToken);
}
