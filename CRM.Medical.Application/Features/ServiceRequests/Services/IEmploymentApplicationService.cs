using CRM.Medical.Application.Common.Responses;
using CRM.Medical.Application.Features.ServiceRequests.CQRS;
using CRM.Medical.Application.Features.ServiceRequests.DTOs;

namespace CRM.Medical.Application.Features.ServiceRequests.Services;

public interface IEmploymentApplicationService
{
    Task<ServiceRequestSubmissionResponseDto> SubmitAsync(SubmitEmploymentApplicationCommand command, CancellationToken cancellationToken);

    Task<PagedResult<EmploymentApplicationRequestDto>> ListAsync(int page, int pageSize, string? status, CancellationToken cancellationToken);
    Task<EmploymentApplicationRequestDto> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<EmploymentApplicationRequestDto> UpdateStatusAsync(int id, string status, string? notes, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
