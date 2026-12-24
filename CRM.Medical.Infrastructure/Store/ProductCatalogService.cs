using CRM.Medical.Application.Authorization;
using CRM.Medical.Application.Common.Queries;
using CRM.Medical.Application.Common.Responses;
using CRM.Medical.Application.Exceptions;
using CRM.Medical.Application.Features.Store.DTOs;
using CRM.Medical.Application.Features.Store.Services;
using CRM.Medical.Infrastructure.Persistence;
using CRM.Medical.Infrastructure.Store.Mapping;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.Store;

public sealed class ProductCatalogService(
    MedicalDbContext db,
    IAccessPolicyEvaluator accessPolicyEvaluator,
    StoreCategoryTree categoryTree) : IProductCatalogService
{
    public Task<IReadOnlyList<ProductCategoryDto>> ListCategoriesAsync(
        bool activeOnly,
        CancellationToken cancellationToken) =>
        categoryTree.BuildCategoryTreeAsync(activeOnly, cancellationToken);

    public async Task<ProductCategoryDto> GetCategoryAsync(int id, bool activeOnly, CancellationToken cancellationToken)
    {
        var query = db.ProductCategories
            .AsNoTracking()
            .Include(c => c.Subcategories)
            .AsQueryable();
        if (activeOnly)
            query = query.Where(c => c.IsActive);
        else
            query = await accessPolicyEvaluator.ApplyAsync(query, "store_product_categories", "read", cancellationToken);

        var category = await query.FirstOrDefaultAsync(c => c.Id == id, cancellationToken)
            ?? throw new ApplicationNotFoundException($"Store category '{id}' was not found.");

        return StoreCatalogMapping.MapCategory(
            category,
            category.Subcategories
                .Where(s => !activeOnly || s.IsActive)
                .OrderBy(s => s.DisplayOrder)
                .Select(s => StoreCatalogMapping.MapCategory(s))
                .ToList());
    }

    public async Task<PagedResult<ProductCardDto>> ListProductsAsync(
        int page,
        int pageSize,
        string? search,
        int? categoryId,
        bool activeOnly,
        CancellationToken cancellationToken)
    {
        var (normalizedPage, normalizedPageSize) = PaginationDefaults.Normalize(page, pageSize);
        var query = db.Products.AsNoTracking().Include(p => p.Category).AsQueryable();

        if (activeOnly)
            query = query.Where(p => p.IsActive && p.Category.IsActive);
        else
            query = await accessPolicyEvaluator.ApplyAsync(query, "store_products", "read", cancellationToken);

        if (categoryId is not null)
            query = query.Where(p => p.CategoryId == categoryId.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(p =>
                p.NameAr.ToLower().Contains(term) ||
                p.NameEn.ToLower().Contains(term) ||
                p.SaleUnit.ToLower().Contains(term));
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(p => p.DisplayOrder)
            .ThenBy(p => p.Id)
            .ApplyPagination(normalizedPage, normalizedPageSize)
            .Select(p => StoreCatalogMapping.MapProductCard(p))
            .ToListAsync(cancellationToken);

        return new PagedResult<ProductCardDto>
        {
            Items = items,
            Page = normalizedPage,
            PageSize = normalizedPageSize,
            TotalCount = total
        };
    }

    public async Task<ProductDetailsDto> GetProductAsync(int id, bool activeOnly, CancellationToken cancellationToken)
    {
        var query = db.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .AsQueryable();
        if (activeOnly)
            query = query.Where(p => p.IsActive && p.Category.IsActive);
        else
            query = await accessPolicyEvaluator.ApplyAsync(query, "store_products", "read", cancellationToken);

        var product = await query.FirstOrDefaultAsync(p => p.Id == id, cancellationToken)
            ?? throw new ApplicationNotFoundException($"Store product '{id}' was not found.");

        return StoreCatalogMapping.MapProductDetails(product);
    }
}
