using CRM.Medical.Application.Features.Insurance.DTOs;
using CRM.Medical.Application.Features.Insurance.Services;
using MediatR;

namespace CRM.Medical.Application.Features.Insurance.CQRS;

public sealed class GetInsuranceApprovalRequestQueryHandler(IInsuranceApprovalRequestService service) : IRequestHandler<GetInsuranceApprovalRequestQuery, InsuranceApprovalRequestDetailsDto>
{
    public Task<InsuranceApprovalRequestDetailsDto> Handle(GetInsuranceApprovalRequestQuery request, CancellationToken cancellationToken) =>
        service.GetByIdAsync(request.Id, cancellationToken);
}
