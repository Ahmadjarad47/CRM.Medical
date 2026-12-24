using CRM.Medical.Application.Authorization;
using CRM.Medical.Application.Features.Store.DTOs;
using CRM.Medical.Infrastructure.Persistence;
using CRM.Medical.Infrastructure.Store.Mapping;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.Store;

/// <summary>Builds the two-level category tree shared by the home page and the catalog.</summary>
public sealed class StoreCategoryTree(MedicalDbContext db, IAccessPolicyEvaluator accessPolicyEvaluator)
{
    public async Task<IReadOnlyList<ProductCategoryDto>> BuildCategoryTreeAsync(
        bool activeOnly,
        CancellationToken cancellationToken)
    {
        var query = db.ProductCategories.AsNoTracking().AsQueryable();
        if (activeOnly)
            query = query.Where(c => c.IsActive);
        else
            query = await accessPolicyEvaluator.ApplyAsync(query, "store_product_categories", "read", cancellationToken);

        var categories = await query.OrderBy(c => c.DisplayOrder).ThenBy(c => c.Id).ToListAsync(cancellationToken);
        var children = categories
            .Where(c => c.ParentCategoryId is not null)
            .GroupBy(c => c.ParentCategoryId!.Value)
            .ToDictionary(g => g.Key, g => g.Select(c => StoreCatalogMapping.MapCategory(c)).ToList());

        return categories
            .Where(c => c.ParentCategoryId is null)
            .Select(c => StoreCatalogMapping.MapCategory(c, children.GetValueOrDefault(c.Id) ?? []))
            .ToList();
    }
}
