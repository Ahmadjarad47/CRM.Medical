using CRM.Medical.Application.Features.ServiceRequests.Services;
using MediatR;

namespace CRM.Medical.Application.Features.ServiceRequests.CQRS;

public sealed class DeleteClientJoinRequestCommandHandler(IClientJoinRequestService service) : IRequestHandler<DeleteClientJoinRequestCommand>
{
    public Task Handle(DeleteClientJoinRequestCommand request, CancellationToken cancellationToken) =>
        service.DeleteAsync(request.Id, cancellationToken);
}
