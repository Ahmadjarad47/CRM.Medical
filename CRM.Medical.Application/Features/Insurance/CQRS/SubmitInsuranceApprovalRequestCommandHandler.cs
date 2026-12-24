using CRM.Medical.Application.Features.Insurance.DTOs;
using CRM.Medical.Application.Features.Insurance.Services;
using MediatR;

namespace CRM.Medical.Application.Features.Insurance.CQRS;

public sealed class SubmitInsuranceApprovalRequestCommandHandler(IInsuranceApprovalRequestService service) : IRequestHandler<SubmitInsuranceApprovalRequestCommand, InsuranceApprovalSubmissionResponseDto>
{
    public Task<InsuranceApprovalSubmissionResponseDto> Handle(SubmitInsuranceApprovalRequestCommand r, CancellationToken ct) =>
        service.SubmitAsync(r, ct);
}
