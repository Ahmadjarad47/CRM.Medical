using CRM.Medical.Application.Features.Insurance.DTOs;
using CRM.Medical.Application.Features.Insurance.Services;
using MediatR;

namespace CRM.Medical.Application.Features.Insurance.CQRS;

public sealed class GetMyInsuranceApprovalRequestQueryHandler(IInsuranceApprovalRequestService service) : IRequestHandler<GetMyInsuranceApprovalRequestQuery, InsuranceApprovalRequestDetailsDto>
{
    public Task<InsuranceApprovalRequestDetailsDto> Handle(GetMyInsuranceApprovalRequestQuery request, CancellationToken cancellationToken) =>
        service.GetMyByIdAsync(request.PatientId, request.Id, cancellationToken);
}
