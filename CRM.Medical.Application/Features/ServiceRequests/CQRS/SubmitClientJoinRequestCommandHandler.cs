using CRM.Medical.Application.Features.ServiceRequests.DTOs;
using CRM.Medical.Application.Features.ServiceRequests.Services;
using MediatR;

namespace CRM.Medical.Application.Features.ServiceRequests.CQRS;

public sealed class SubmitClientJoinRequestCommandHandler(IClientJoinRequestService service) : IRequestHandler<SubmitClientJoinRequestCommand, ServiceRequestSubmissionResponseDto>
{
    public Task<ServiceRequestSubmissionResponseDto> Handle(SubmitClientJoinRequestCommand r, CancellationToken ct) =>
        service.SubmitAsync(r, ct);
}
