using CRM.Medical.Application.Common.Responses;
using CRM.Medical.Application.Features.ServiceRequests.DTOs;
using CRM.Medical.Application.Features.ServiceRequests.Services;
using MediatR;

namespace CRM.Medical.Application.Features.ServiceRequests.CQRS;

public sealed class ListVacantJobsQueryHandler(IVacantJobsService service) : IRequestHandler<ListVacantJobsQuery, PagedResult<VacantJobDto>>
{
    public Task<PagedResult<VacantJobDto>> Handle(ListVacantJobsQuery request, CancellationToken cancellationToken) =>
        service.ListAsync(request.Page, request.PageSize, request.IncludeInactive, cancellationToken);
}
