using CRM.Medical.Application.Common.Time;
using CRM.Medical.Application.Exceptions;
using CRM.Medical.Application.Features.Store.DTOs;
using CRM.Medical.Application.Features.Store.Services;
using CRM.Medical.Domain.Entities.Store;
using CRM.Medical.Infrastructure.Persistence;
using CRM.Medical.Infrastructure.Store.Mapping;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.Store;

public sealed class StoreHomeService(
    MedicalDbContext db,
    IDateTimeProvider clock,
    StoreCategoryTree categoryTree,
    StoreSettingsProvider settingsProvider) : IStoreHomeService
{
    public async Task<StoreHomeDto> GetHomeAsync(CancellationToken cancellationToken)
    {
        var settings = await settingsProvider.GetOrCreateSettingsAsync(cancellationToken);
        var categories = await categoryTree.BuildCategoryTreeAsync(activeOnly: true, cancellationToken);
        var banners = await ActiveBanners().Where(b => b.CategoryId == null)
            .OrderBy(b => b.DisplayOrder)
            .Select(b => StoreCatalogMapping.MapBanner(b))
            .ToListAsync(cancellationToken);
        var sliders = await ListActiveSlidersAsync(cancellationToken);

        return new StoreHomeDto(StoreCatalogMapping.MapSetting(settings), categories, banners, sliders);
    }

    public async Task<CategoryPageDto> GetCategoryPageAsync(int categoryId, CancellationToken cancellationToken)
    {
        var category = await db.ProductCategories
            .AsNoTracking()
            .Include(c => c.Subcategories.Where(s => s.IsActive))
            .FirstOrDefaultAsync(c => c.Id == categoryId && c.IsActive, cancellationToken)
            ?? throw new ApplicationNotFoundException($"Store category '{categoryId}' was not found.");

        var products = await db.Products
            .AsNoTracking()
            .Where(p => p.CategoryId == categoryId && p.IsActive && p.Category.IsActive)
            .OrderBy(p => p.DisplayOrder)
            .ThenBy(p => p.Id)
            .Select(p => StoreCatalogMapping.MapProductCard(p))
            .ToListAsync(cancellationToken);

        var banners = await ActiveBanners()
            .Where(b => b.CategoryId == categoryId)
            .OrderBy(b => b.DisplayOrder)
            .Select(b => StoreCatalogMapping.MapBanner(b))
            .ToListAsync(cancellationToken);

        return new CategoryPageDto(
            StoreCatalogMapping.MapCategory(category, category.Subcategories.Where(s => s.IsActive).Select(s => StoreCatalogMapping.MapCategory(s)).ToList()),
            category.Subcategories.Where(s => s.IsActive).OrderBy(s => s.DisplayOrder).Select(s => StoreCatalogMapping.MapCategory(s)).ToList(),
            products,
            banners,
            await ListActiveSlidersAsync(cancellationToken));
    }

    private async Task<IReadOnlyList<StoreSliderDto>> ListActiveSlidersAsync(CancellationToken cancellationToken)
    {
        var sliders = await db.StoreSliders
            .AsNoTracking()
            .Where(s => s.IsActive)
            .Include(s => s.Products.OrderBy(sp => sp.DisplayOrder))
            .ThenInclude(sp => sp.Product)
            .ThenInclude(p => p.Category)
            .OrderBy(s => s.DisplayOrder)
            .ToListAsync(cancellationToken);

        return sliders.Select(StoreCatalogMapping.MapSlider).ToList();
    }

    private IQueryable<StoreBanner> ActiveBanners()
    {
        var now = clock.UtcNow;
        return db.StoreBanners.AsNoTracking()
            .Where(b => b.IsActive &&
                        (b.StartsAt == null || b.StartsAt <= now) &&
                        (b.EndsAt == null || b.EndsAt >= now));
    }
}
