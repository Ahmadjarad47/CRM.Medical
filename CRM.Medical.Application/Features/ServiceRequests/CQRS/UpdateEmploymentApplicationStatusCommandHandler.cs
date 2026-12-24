using CRM.Medical.Application.Features.ServiceRequests.DTOs;
using CRM.Medical.Application.Features.ServiceRequests.Services;
using MediatR;

namespace CRM.Medical.Application.Features.ServiceRequests.CQRS;

public sealed class UpdateEmploymentApplicationStatusCommandHandler(IEmploymentApplicationService service) : IRequestHandler<UpdateEmploymentApplicationStatusCommand, EmploymentApplicationRequestDto>
{
    public Task<EmploymentApplicationRequestDto> Handle(UpdateEmploymentApplicationStatusCommand request, CancellationToken cancellationToken) =>
        service.UpdateStatusAsync(request.Id, request.Status, request.Notes, cancellationToken);
}
