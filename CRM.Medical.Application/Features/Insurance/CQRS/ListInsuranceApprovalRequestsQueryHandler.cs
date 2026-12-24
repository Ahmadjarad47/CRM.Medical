using CRM.Medical.Application.Common.Responses;
using CRM.Medical.Application.Features.Insurance.DTOs;
using CRM.Medical.Application.Features.Insurance.Services;
using MediatR;

namespace CRM.Medical.Application.Features.Insurance.CQRS;

public sealed class ListInsuranceApprovalRequestsQueryHandler(IInsuranceApprovalRequestService service) : IRequestHandler<ListInsuranceApprovalRequestsQuery, PagedResult<InsuranceApprovalRequestDto>>
{
    public Task<PagedResult<InsuranceApprovalRequestDto>> Handle(ListInsuranceApprovalRequestsQuery request, CancellationToken cancellationToken) =>
        service.ListAsync(request.Page, request.PageSize, request.Status, request.Search, cancellationToken);
}
