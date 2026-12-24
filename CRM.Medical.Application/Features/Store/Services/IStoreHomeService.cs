using CRM.Medical.Application.Features.Store.DTOs;

namespace CRM.Medical.Application.Features.Store.Services;

public interface IStoreHomeService
{
    Task<StoreHomeDto> GetHomeAsync(CancellationToken cancellationToken);
    Task<CategoryPageDto> GetCategoryPageAsync(int categoryId, CancellationToken cancellationToken);
}
