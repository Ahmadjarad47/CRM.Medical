using CRM.Medical.Application.Features.Availabilities.CQRS;
using CRM.Medical.Application.Features.Availabilities.DTOs;

namespace CRM.Medical.Application.Features.Availabilities.Services;

public interface IAvailabilityService
{
    Task<IReadOnlyList<AvailabilityDto>> ListAsync(string? userId, CancellationToken cancellationToken);

    Task<AvailabilityDto> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<AvailabilityDto> CreateAsync(CreateAvailabilityCommand command, CancellationToken cancellationToken);

    Task UpdateAsync(UpdateAvailabilityCommand command, CancellationToken cancellationToken);

    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
