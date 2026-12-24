using CRM.Medical.Application.Common.Responses;
using CRM.Medical.Application.Features.ExternalPatients.CQRS;
using CRM.Medical.Application.Features.ExternalPatients.DTOs;

namespace CRM.Medical.Application.Features.ExternalPatients.Services;

public interface IExternalPatientService
{
    Task<PagedResult<ExternalPatientDto>> ListAsync(
        int page,
        int pageSize,
        string? search,
        CancellationToken cancellationToken);

    Task<ExternalPatientDto> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<ExternalPatientDto> CreateAsync(CreateExternalPatientCommand command, CancellationToken cancellationToken);

    Task LinkToDirectPatientAsync(int externalPatientId, string directPatientUserId, CancellationToken cancellationToken);
}
