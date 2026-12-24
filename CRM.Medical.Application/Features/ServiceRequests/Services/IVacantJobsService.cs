using CRM.Medical.Application.Common.Responses;
using CRM.Medical.Application.Features.ServiceRequests.CQRS;
using CRM.Medical.Application.Features.ServiceRequests.DTOs;

namespace CRM.Medical.Application.Features.ServiceRequests.Services;

public interface IVacantJobsService
{
    Task<PagedResult<VacantJobDto>> ListAsync(int page, int pageSize, bool includeInactive, CancellationToken cancellationToken);
    Task<VacantJobDto> GetByIdAsync(int id, bool includeInactive, CancellationToken cancellationToken);
    Task<VacantJobDto> CreateAsync(SaveVacantJobCommand command, CancellationToken cancellationToken);
    Task<VacantJobDto> UpdateAsync(int id, SaveVacantJobCommand command, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
