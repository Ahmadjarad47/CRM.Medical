using CRM.Medical.Application.Common.Responses;
using CRM.Medical.Application.Features.ServiceRequests.CQRS;
using CRM.Medical.Application.Features.ServiceRequests.DTOs;

namespace CRM.Medical.Application.Features.ServiceRequests.Services;

public interface IContractServiceRequestService
{
    Task<ServiceRequestSubmissionResponseDto> SubmitAsync(SubmitContractServiceRequestCommand command, CancellationToken cancellationToken);

    Task<PagedResult<ContractServiceRequestDto>> ListAsync(int page, int pageSize, string? status, CancellationToken cancellationToken);
    Task<ContractServiceRequestDto> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<ContractServiceRequestDto> UpdateStatusAsync(int id, string status, string? notes, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
