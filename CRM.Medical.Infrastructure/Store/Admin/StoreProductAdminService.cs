using CRM.Medical.Application.Authorization;
using CRM.Medical.Application.Common.Storage;
using CRM.Medical.Application.Exceptions;
using CRM.Medical.Application.Features.Store.Commands.SaveStoreProduct;
using CRM.Medical.Application.Features.Store.DTOs;
using CRM.Medical.Application.Features.Store.Services;
using CRM.Medical.Domain.Entities.Store;
using CRM.Medical.Infrastructure.Common;
using CRM.Medical.Infrastructure.Persistence;
using CRM.Medical.Infrastructure.Store.Rules;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.Store;

public sealed class StoreProductAdminService(
    MedicalDbContext db,
    IAccessPolicyEvaluator accessPolicyEvaluator,
    IFileStorageService fileStorage,
    IProductCatalogService catalog) : IStoreProductAdminService
{
    private const string Resource = "store_products";

    public async Task<ProductDetailsDto> CreateAsync(SaveStoreProductCommand command, CancellationToken cancellationToken)
    {
        if (command.Image is not { Length: > 0 } image)
            throw new ApplicationBadRequestException("Image file is required.");

        await ValidateAsync(command, cancellationToken);
        var entity = new Product();
        Apply(entity, command);

        await RequireAccessAsync(entity, "create", cancellationToken);
        entity.ImageUrl = await fileStorage.UploadImageAsync(image, cancellationToken);

        db.Products.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return await catalog.GetProductAsync(entity.Id, activeOnly: false, cancellationToken);
    }

    public async Task<ProductDetailsDto> UpdateAsync(
        int id,
        SaveStoreProductCommand command,
        CancellationToken cancellationToken)
    {
        var entity = await FindAsync(id, cancellationToken);
        await RequireAccessAsync(entity, "update", cancellationToken);
        await ValidateAsync(command, cancellationToken);

        Apply(entity, command);
        if (command.Image is { Length: > 0 } image)
            entity.ImageUrl = await fileStorage.UploadImageAsync(image, cancellationToken);

        await db.SaveChangesAsync(cancellationToken);
        return await catalog.GetProductAsync(id, activeOnly: false, cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await FindAsync(id, cancellationToken);
        await RequireAccessAsync(entity, "delete", cancellationToken);

        var hasReferences =
            await db.StoreOrderItems.AnyAsync(i => i.ProductId == id, cancellationToken) ||
            await db.CartItems.AnyAsync(i => i.ProductId == id, cancellationToken) ||
            await db.StoreSliderProducts.AnyAsync(i => i.ProductId == id, cancellationToken);

        // Preserve existing carts, sliders, and order history by deactivating referenced products.
        if (hasReferences)
            entity.IsActive = false;
        else
            db.Products.Remove(entity);

        await db.SaveChangesAsync(cancellationToken);
    }

    private static void Apply(Product entity, SaveStoreProductCommand command)
    {
        entity.CategoryId = command.CategoryId;
        entity.NameAr = command.NameAr.Trim();
        entity.NameEn = command.NameEn.Trim();
        entity.Description = command.Description?.Trim();
        entity.SaleUnit = command.SaleUnit.Trim();
        entity.Price = command.Price;
        entity.DiscountPrice = command.DiscountPrice;
        entity.TopBadge = command.TopBadge?.Trim();
        entity.DisplayOrder = command.DisplayOrder;
        entity.IsRecommended = command.IsRecommended;
        entity.IsBestSeller = command.IsBestSeller;
        entity.IsActive = command.IsActive;
    }

    private async Task ValidateAsync(SaveStoreProductCommand command, CancellationToken cancellationToken)
    {
        if (!await db.ProductCategories.AnyAsync(c => c.Id == command.CategoryId && c.IsActive, cancellationToken))
            throw new ApplicationBadRequestException($"Active category '{command.CategoryId}' was not found.");

        ProductRules.ValidateProductPrices(command.Price, command.DiscountPrice);
    }

    private async Task<Product> FindAsync(int id, CancellationToken cancellationToken) =>
        await db.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken)
        ?? throw new ApplicationNotFoundException($"Store product '{id}' was not found.");

    private Task RequireAccessAsync(Product entity, string action, CancellationToken cancellationToken) =>
        accessPolicyEvaluator.RequireAccessAsync(entity, Resource, action, "store resource", cancellationToken);
}
