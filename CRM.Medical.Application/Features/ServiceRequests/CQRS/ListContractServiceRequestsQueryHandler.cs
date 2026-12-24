using CRM.Medical.Application.Common.Responses;
using CRM.Medical.Application.Features.ServiceRequests.DTOs;
using CRM.Medical.Application.Features.ServiceRequests.Services;
using MediatR;

namespace CRM.Medical.Application.Features.ServiceRequests.CQRS;

public sealed class ListContractServiceRequestsQueryHandler(IContractServiceRequestService service) : IRequestHandler<ListContractServiceRequestsQuery, PagedResult<ContractServiceRequestDto>>
{
    public Task<PagedResult<ContractServiceRequestDto>> Handle(ListContractServiceRequestsQuery request, CancellationToken cancellationToken) =>
        service.ListAsync(request.Page, request.PageSize, request.Status, cancellationToken);
}
