using CRM.Medical.Application.Common.Responses;
using CRM.Medical.Application.Features.ServiceRequests.DTOs;
using CRM.Medical.Application.Features.ServiceRequests.Services;
using MediatR;

namespace CRM.Medical.Application.Features.ServiceRequests.CQRS;

public sealed class ListEmploymentApplicationsQueryHandler(IEmploymentApplicationService service) : IRequestHandler<ListEmploymentApplicationsQuery, PagedResult<EmploymentApplicationRequestDto>>
{
    public Task<PagedResult<EmploymentApplicationRequestDto>> Handle(ListEmploymentApplicationsQuery request, CancellationToken cancellationToken) =>
        service.ListAsync(request.Page, request.PageSize, request.Status, cancellationToken);
}
