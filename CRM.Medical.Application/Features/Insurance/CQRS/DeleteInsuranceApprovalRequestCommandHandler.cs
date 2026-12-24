using CRM.Medical.Application.Features.Insurance.Services;
using MediatR;

namespace CRM.Medical.Application.Features.Insurance.CQRS;

public sealed class DeleteInsuranceApprovalRequestCommandHandler(IInsuranceApprovalRequestService service) : IRequestHandler<DeleteInsuranceApprovalRequestCommand>
{
    public Task Handle(DeleteInsuranceApprovalRequestCommand request, CancellationToken cancellationToken) =>
        service.DeleteAsync(request.Id, cancellationToken);
}
