using CRM.Medical.Application.Features.ServiceRequests.Services;
using MediatR;

namespace CRM.Medical.Application.Features.ServiceRequests.CQRS;

public sealed class DeleteContractServiceRequestCommandHandler(IContractServiceRequestService service) : IRequestHandler<DeleteContractServiceRequestCommand>
{
    public Task Handle(DeleteContractServiceRequestCommand request, CancellationToken cancellationToken) =>
        service.DeleteAsync(request.Id, cancellationToken);
}
