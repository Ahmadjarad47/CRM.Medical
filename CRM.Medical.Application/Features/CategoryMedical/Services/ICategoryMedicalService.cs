using CRM.Medical.Application.Common.Responses;
using CRM.Medical.Application.Features.CategoryMedical.CQRS;
using CRM.Medical.Application.Features.CategoryMedical.DTOs;

namespace CRM.Medical.Application.Features.CategoryMedical.Services;

public interface ICategoryMedicalService
{
    Task<PagedResult<CategoryMedicalDto>> ListAsync(
        int page,
        int pageSize,
        string? search,
        bool? activeOnly,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<CategoryMedicalDto>> ListAllAsync(
        bool activeOnly,
        CancellationToken cancellationToken);

    Task<CategoryMedicalDto> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<CategoryMedicalDto> CreateAsync(CreateCategoryMedicalCommand command, CancellationToken cancellationToken);

    Task UpdateAsync(UpdateCategoryMedicalCommand command, CancellationToken cancellationToken);

    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
