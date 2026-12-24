using CRM.Medical.Application.Authorization;
using CRM.Medical.Application.Common.Storage;
using CRM.Medical.Application.Exceptions;
using CRM.Medical.Application.Features.Store.Commands.CreateStoreCategory;
using CRM.Medical.Application.Features.Store.Commands.UpdateStoreCategory;
using CRM.Medical.Application.Features.Store.DTOs;
using CRM.Medical.Application.Features.Store.Services;
using CRM.Medical.Domain.Entities.Store;
using CRM.Medical.Infrastructure.Common;
using CRM.Medical.Infrastructure.Persistence;
using CRM.Medical.Infrastructure.Store.Mapping;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.Store;

public sealed class StoreCategoryAdminService(
    MedicalDbContext db,
    IAccessPolicyEvaluator accessPolicyEvaluator,
    IFileStorageService fileStorage) : IStoreCategoryAdminService
{
    private const string Resource = "store_product_categories";

    public async Task<ProductCategoryDto> CreateAsync(CreateStoreCategoryCommand command, CancellationToken cancellationToken)
    {
        await EnsureParentAllowedAsync(command.ParentCategoryId, exceptCategoryId: null, cancellationToken);
        var entity = new ProductCategory
        {
            NameAr = command.NameAr.Trim(),
            NameEn = command.NameEn.Trim(),
            Description = command.Description?.Trim(),
            ParentCategoryId = command.ParentCategoryId,
            DisplayOrder = command.DisplayOrder,
            IsActive = command.IsActive
        };

        await RequireAccessAsync(entity, "create", cancellationToken);
        if (command.Image is { Length: > 0 } image)
            entity.ImageUrl = await fileStorage.UploadImageAsync(image, cancellationToken);

        db.ProductCategories.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return StoreCatalogMapping.MapCategory(entity);
    }

    public async Task<ProductCategoryDto> UpdateAsync(UpdateStoreCategoryCommand command, CancellationToken cancellationToken)
    {
        var entity = await FindAsync(command.Id, cancellationToken);
        await RequireAccessAsync(entity, "update", cancellationToken);
        await EnsureParentAllowedAsync(command.ParentCategoryId, command.Id, cancellationToken);

        entity.NameAr = command.NameAr.Trim();
        entity.NameEn = command.NameEn.Trim();
        entity.Description = command.Description?.Trim();
        entity.ParentCategoryId = command.ParentCategoryId;
        entity.DisplayOrder = command.DisplayOrder;
        entity.IsActive = command.IsActive;
        if (command.Image is { Length: > 0 } image)
            entity.ImageUrl = await fileStorage.UploadImageAsync(image, cancellationToken);

        await db.SaveChangesAsync(cancellationToken);
        return StoreCatalogMapping.MapCategory(entity);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await FindAsync(id, cancellationToken);
        await RequireAccessAsync(entity, "delete", cancellationToken);

        var hasChildren = await db.ProductCategories.AnyAsync(c => c.ParentCategoryId == id, cancellationToken);
        var hasProducts = await db.Products.AnyAsync(p => p.CategoryId == id, cancellationToken);
        if (hasChildren || hasProducts)
            throw new ApplicationConflictException("Cannot delete a category that has subcategories or products.");

        db.ProductCategories.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task<ProductCategory> FindAsync(int id, CancellationToken cancellationToken) =>
        await db.ProductCategories.FirstOrDefaultAsync(c => c.Id == id, cancellationToken)
        ?? throw new ApplicationNotFoundException($"Store category '{id}' was not found.");

    private Task RequireAccessAsync(ProductCategory entity, string action, CancellationToken cancellationToken) =>
        accessPolicyEvaluator.RequireAccessAsync(entity, Resource, action, "store resource", cancellationToken);

    private async Task EnsureParentAllowedAsync(
        int? parentCategoryId,
        int? exceptCategoryId,
        CancellationToken cancellationToken)
    {
        if (parentCategoryId is null)
            return;
        if (exceptCategoryId == parentCategoryId)
            throw new ApplicationBadRequestException("A category cannot be its own parent.");

        var parent = await db.ProductCategories.FirstOrDefaultAsync(c => c.Id == parentCategoryId.Value, cancellationToken)
            ?? throw new ApplicationNotFoundException($"Parent category '{parentCategoryId}' was not found.");
        if (parent.ParentCategoryId is not null)
            throw new ApplicationBadRequestException("Category nesting cannot exceed two levels.");

        if (exceptCategoryId is not null
            && await db.ProductCategories.AnyAsync(c => c.ParentCategoryId == exceptCategoryId.Value, cancellationToken))
        {
            throw new ApplicationBadRequestException("A category with subcategories cannot be moved under another category.");
        }
    }
}
