using CRM.Medical.Application.Features.ServiceRequests.DTOs;
using CRM.Medical.Application.Features.ServiceRequests.Services;
using MediatR;

namespace CRM.Medical.Application.Features.ServiceRequests.CQRS;

public sealed class SaveVacantJobCommandHandler(IVacantJobsService service) : IRequestHandler<SaveVacantJobCommand, VacantJobDto>
{
    public Task<VacantJobDto> Handle(SaveVacantJobCommand r, CancellationToken ct) =>
        r.Id is null
            ? service.CreateAsync(r, ct)
            : service.UpdateAsync(r.Id.Value, r, ct);
}
