using CRM.Medical.Application.Common.Responses;
using CRM.Medical.Application.Features.Store.DTOs;

namespace CRM.Medical.Application.Features.Store.Services;

public interface IProductCatalogService
{
    Task<IReadOnlyList<ProductCategoryDto>> ListCategoriesAsync(bool activeOnly, CancellationToken cancellationToken);
    Task<ProductCategoryDto> GetCategoryAsync(int id, bool activeOnly, CancellationToken cancellationToken);
    Task<PagedResult<ProductCardDto>> ListProductsAsync(
        int page,
        int pageSize,
        string? search,
        int? categoryId,
        bool activeOnly,
        CancellationToken cancellationToken);
    Task<ProductDetailsDto> GetProductAsync(int id, bool activeOnly, CancellationToken cancellationToken);
}
