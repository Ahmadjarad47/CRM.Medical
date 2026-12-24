using CRM.Medical.Application.Features.ServiceRequests.DTOs;
using CRM.Medical.Application.Features.ServiceRequests.Services;
using MediatR;

namespace CRM.Medical.Application.Features.ServiceRequests.CQRS;

public sealed class UpdateContractServiceRequestStatusCommandHandler(IContractServiceRequestService service) : IRequestHandler<UpdateContractServiceRequestStatusCommand, ContractServiceRequestDto>
{
    public Task<ContractServiceRequestDto> Handle(UpdateContractServiceRequestStatusCommand request, CancellationToken cancellationToken) =>
        service.UpdateStatusAsync(request.Id, request.Status, request.Notes, cancellationToken);
}
