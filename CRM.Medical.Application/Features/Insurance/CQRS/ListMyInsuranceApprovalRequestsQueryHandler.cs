using CRM.Medical.Application.Common.Responses;
using CRM.Medical.Application.Features.Insurance.DTOs;
using CRM.Medical.Application.Features.Insurance.Services;
using MediatR;

namespace CRM.Medical.Application.Features.Insurance.CQRS;

public sealed class ListMyInsuranceApprovalRequestsQueryHandler(IInsuranceApprovalRequestService service) : IRequestHandler<ListMyInsuranceApprovalRequestsQuery, PagedResult<InsuranceApprovalRequestDto>>
{
    public Task<PagedResult<InsuranceApprovalRequestDto>> Handle(ListMyInsuranceApprovalRequestsQuery request, CancellationToken cancellationToken) =>
        service.ListMyAsync(request.PatientId, request.Page, request.PageSize, cancellationToken);
}
