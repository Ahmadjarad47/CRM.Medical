using CRM.Medical.Application.Features.ServiceRequests.DTOs;
using CRM.Medical.Application.Features.ServiceRequests.Services;
using MediatR;

namespace CRM.Medical.Application.Features.ServiceRequests.CQRS;

public sealed class SubmitEmploymentApplicationCommandHandler(IEmploymentApplicationService service) : IRequestHandler<SubmitEmploymentApplicationCommand, ServiceRequestSubmissionResponseDto>
{
    public Task<ServiceRequestSubmissionResponseDto> Handle(SubmitEmploymentApplicationCommand r, CancellationToken ct) =>
        service.SubmitAsync(r, ct);
}
