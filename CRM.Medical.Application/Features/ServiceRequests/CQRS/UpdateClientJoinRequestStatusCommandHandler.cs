using CRM.Medical.Application.Features.ServiceRequests.DTOs;
using CRM.Medical.Application.Features.ServiceRequests.Services;
using MediatR;

namespace CRM.Medical.Application.Features.ServiceRequests.CQRS;

public sealed class UpdateClientJoinRequestStatusCommandHandler(IClientJoinRequestService service) : IRequestHandler<UpdateClientJoinRequestStatusCommand, ClientJoinRequestDto>
{
    public Task<ClientJoinRequestDto> Handle(UpdateClientJoinRequestStatusCommand request, CancellationToken cancellationToken) =>
        service.UpdateStatusAsync(request.Id, request.Status, request.Notes, cancellationToken);
}
