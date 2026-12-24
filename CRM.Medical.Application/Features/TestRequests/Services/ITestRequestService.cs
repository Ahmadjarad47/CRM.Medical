using CRM.Medical.Application.Common.Responses;
using CRM.Medical.Application.Features.TestRequests.CQRS;
using CRM.Medical.Application.Features.TestRequests.DTOs;

namespace CRM.Medical.Application.Features.TestRequests.Services;

public interface ITestRequestService
{
    Task<PagedResult<GroupedTestRequestDto>> ListAsync(
        int page,
        int pageSize,
        string? search,
        CancellationToken cancellationToken);

    Task<GroupedTestRequestDto> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<GroupedTestRequestDto> CreateAsync(CreateTestRequestCommand command, CancellationToken cancellationToken);

    Task UpdateAsync(UpdateTestRequestCommand command, CancellationToken cancellationToken);

    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
