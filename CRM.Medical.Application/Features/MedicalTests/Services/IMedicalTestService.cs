using CRM.Medical.Application.Common.Responses;
using CRM.Medical.Application.Features.MedicalTests.CQRS;
using CRM.Medical.Application.Features.MedicalTests.DTOs;
using CRM.Medical.Domain.Enums;

namespace CRM.Medical.Application.Features.MedicalTests.Services;

public interface IMedicalTestService
{
    Task<PagedResult<MedicalTestDto>> ListAsync(
        int page,
        int pageSize,
        string? search,
        int? categoryMedicalId,
        CancellationToken cancellationToken);

    Task<MedicalTestDto> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<MedicalTestDto> CreateAsync(CreateMedicalTestCommand command, CancellationToken cancellationToken);

    Task UpdateAsync(UpdateMedicalTestCommand command, CancellationToken cancellationToken);

    Task ToggleStatusAsync(int id, MedicalTestStatus status, CancellationToken cancellationToken);

    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
