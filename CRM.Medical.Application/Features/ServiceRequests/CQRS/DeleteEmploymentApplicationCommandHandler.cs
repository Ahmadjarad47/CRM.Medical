using CRM.Medical.Application.Features.ServiceRequests.Services;
using MediatR;

namespace CRM.Medical.Application.Features.ServiceRequests.CQRS;

public sealed class DeleteEmploymentApplicationCommandHandler(IEmploymentApplicationService service) : IRequestHandler<DeleteEmploymentApplicationCommand>
{
    public Task Handle(DeleteEmploymentApplicationCommand request, CancellationToken cancellationToken) =>
        service.DeleteAsync(request.Id, cancellationToken);
}
