using CRM.Medical.Application.Common.Responses;
using CRM.Medical.Application.Features.ServiceRequests.CQRS;
using CRM.Medical.Application.Features.ServiceRequests.DTOs;

namespace CRM.Medical.Application.Features.ServiceRequests.Services;

public interface IClientJoinRequestService
{
    Task<ServiceRequestSubmissionResponseDto> SubmitAsync(SubmitClientJoinRequestCommand command, CancellationToken cancellationToken);

    Task<PagedResult<ClientJoinRequestDto>> ListAsync(int page, int pageSize, string? status, CancellationToken cancellationToken);
    Task<ClientJoinRequestDto> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<ClientJoinRequestDto> UpdateStatusAsync(int id, string status, string? notes, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
