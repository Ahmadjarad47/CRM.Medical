using CRM.Medical.Application.Features.Insurance.DTOs;
using CRM.Medical.Application.Features.Insurance.Services;
using MediatR;

namespace CRM.Medical.Application.Features.Insurance.CQRS;

public sealed class UpdateInsuranceApprovalRequestStatusCommandHandler(IInsuranceApprovalRequestService service) : IRequestHandler<UpdateInsuranceApprovalRequestStatusCommand, InsuranceApprovalRequestDetailsDto>
{
    public Task<InsuranceApprovalRequestDetailsDto> Handle(UpdateInsuranceApprovalRequestStatusCommand request, CancellationToken cancellationToken) =>
        service.UpdateStatusAsync(request.Id, request.Status, request.Notes, request.RejectionReason, cancellationToken);
}
