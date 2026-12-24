using CRM.Medical.Application.Features.ServiceRequests.DTOs;
using CRM.Medical.Application.Features.ServiceRequests.Services;
using MediatR;

namespace CRM.Medical.Application.Features.ServiceRequests.CQRS;

public sealed class SubmitContractServiceRequestCommandHandler(IContractServiceRequestService service) : IRequestHandler<SubmitContractServiceRequestCommand, ServiceRequestSubmissionResponseDto>
{
    public Task<ServiceRequestSubmissionResponseDto> Handle(SubmitContractServiceRequestCommand r, CancellationToken ct) =>
        service.SubmitAsync(r, ct);
}
