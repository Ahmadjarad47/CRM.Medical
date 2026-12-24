using CRM.Medical.Application.Common.Responses;
using CRM.Medical.Application.Features.TestResults.CQRS;
using CRM.Medical.Application.Features.TestResults.DTOs;

namespace CRM.Medical.Application.Features.TestResults.Services;

public interface ITestResultService
{
    Task<PagedResult<TestResultDto>> ListAsync(
        int page,
        int pageSize,
        string? search,
        int? testRequestId,
        CancellationToken cancellationToken);

    Task<TestResultDto> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<TestResultDto> GetByTestRequestIdAsync(int testRequestId, CancellationToken cancellationToken);

    Task<TestResultDto> CreateAsync(CreateTestResultCommand command, CancellationToken cancellationToken);

    Task UpdateAsync(UpdateTestResultCommand command, CancellationToken cancellationToken);

    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
