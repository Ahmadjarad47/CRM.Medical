using CRM.Medical.Application.Features.ServiceRequests.DTOs;
using CRM.Medical.Application.Features.ServiceRequests.Services;
using MediatR;

namespace CRM.Medical.Application.Features.ServiceRequests.CQRS;

public sealed class GetClientJoinRequestQueryHandler(IClientJoinRequestService service) : IRequestHandler<GetClientJoinRequestQuery, ClientJoinRequestDto>
{
    public Task<ClientJoinRequestDto> Handle(GetClientJoinRequestQuery request, CancellationToken cancellationToken) =>
        service.GetByIdAsync(request.Id, cancellationToken);
}
