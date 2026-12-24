using CRM.Medical.Application.Common.Responses;
using CRM.Medical.Application.Features.ServiceRequests.DTOs;
using CRM.Medical.Application.Features.ServiceRequests.Services;
using MediatR;

namespace CRM.Medical.Application.Features.ServiceRequests.CQRS;

public sealed class ListClientJoinRequestsQueryHandler(IClientJoinRequestService service) : IRequestHandler<ListClientJoinRequestsQuery, PagedResult<ClientJoinRequestDto>>
{
    public Task<PagedResult<ClientJoinRequestDto>> Handle(ListClientJoinRequestsQuery request, CancellationToken cancellationToken) =>
        service.ListAsync(request.Page, request.PageSize, request.Status, cancellationToken);
}
