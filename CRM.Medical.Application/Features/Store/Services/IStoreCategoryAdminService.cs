using CRM.Medical.Application.Features.Store.Commands.CreateStoreCategory;
using CRM.Medical.Application.Features.Store.Commands.UpdateStoreCategory;
using CRM.Medical.Application.Features.Store.DTOs;

namespace CRM.Medical.Application.Features.Store.Services;

public interface IStoreCategoryAdminService
{
    Task<ProductCategoryDto> CreateAsync(CreateStoreCategoryCommand command, CancellationToken cancellationToken);
    Task<ProductCategoryDto> UpdateAsync(UpdateStoreCategoryCommand command, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
