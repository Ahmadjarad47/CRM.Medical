using CRM.Medical.Application.Features.ServiceRequests.Services;
using MediatR;

namespace CRM.Medical.Application.Features.ServiceRequests.CQRS;

public sealed class DeleteVacantJobCommandHandler(IVacantJobsService service) : IRequestHandler<DeleteVacantJobCommand>
{
    public Task Handle(DeleteVacantJobCommand request, CancellationToken cancellationToken) =>
        service.DeleteAsync(request.Id, cancellationToken);
}
