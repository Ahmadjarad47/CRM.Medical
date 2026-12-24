using CRM.Medical.Application.Authorization;
using CRM.Medical.Application.Common.Storage;
using CRM.Medical.Application.Exceptions;
using CRM.Medical.Application.Features.Store.Commands.SaveStoreBanner;
using CRM.Medical.Application.Features.Store.DTOs;
using CRM.Medical.Application.Features.Store.Services;
using CRM.Medical.Domain.Entities.Store;
using CRM.Medical.Infrastructure.Common;
using CRM.Medical.Infrastructure.Persistence;
using CRM.Medical.Infrastructure.Store.Mapping;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.Store;

public sealed class StoreBannerService(
    MedicalDbContext db,
    IAccessPolicyEvaluator accessPolicyEvaluator,
    IFileStorageService fileStorage) : IStoreBannerService
{
    private const string Resource = "store_banners";
    private const string UploadFolder = "banners";

    public async Task<IReadOnlyList<StoreBannerDto>> ListAsync(CancellationToken cancellationToken)
    {
        var query = await accessPolicyEvaluator.ApplyAsync(db.StoreBanners.AsNoTracking(), Resource, "read", cancellationToken);
        return await query
            .OrderBy(b => b.DisplayOrder)
            .Select(b => StoreCatalogMapping.MapBanner(b))
            .ToListAsync(cancellationToken);
    }

    public async Task<StoreBannerDto> CreateAsync(SaveStoreBannerCommand command, CancellationToken cancellationToken)
    {
        if (command.Image is not { Length: > 0 } image)
            throw new ApplicationBadRequestException("Banner image or media file is required.");

        await EnsureCategoryExistsAsync(command.CategoryId, cancellationToken);
        var entity = new StoreBanner();
        Apply(entity, command);

        await RequireAccessAsync(entity, "create", cancellationToken);
        entity.ImageUrl = await fileStorage.UploadFileAsync(image, UploadFolder, cancellationToken);

        db.StoreBanners.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return StoreCatalogMapping.MapBanner(entity);
    }

    public async Task<StoreBannerDto> UpdateAsync(int id, SaveStoreBannerCommand command, CancellationToken cancellationToken)
    {
        await EnsureCategoryExistsAsync(command.CategoryId, cancellationToken);
        var entity = await FindAsync(id, cancellationToken);
        await RequireAccessAsync(entity, "update", cancellationToken);

        Apply(entity, command);
        if (command.Image is { Length: > 0 } image)
            entity.ImageUrl = await fileStorage.UploadFileAsync(image, UploadFolder, cancellationToken);

        await db.SaveChangesAsync(cancellationToken);
        return StoreCatalogMapping.MapBanner(entity);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await FindAsync(id, cancellationToken);
        await RequireAccessAsync(entity, "delete", cancellationToken);
        db.StoreBanners.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
    }

    private static void Apply(StoreBanner entity, SaveStoreBannerCommand command)
    {
        entity.Title = command.Title.Trim();
        entity.LinkUrl = command.LinkUrl?.Trim();
        entity.Location = command.Location.Trim();
        entity.CategoryId = command.CategoryId;
        entity.DisplayOrder = command.DisplayOrder;
        entity.IsActive = command.IsActive;
        entity.StartsAt = command.StartsAt;
        entity.EndsAt = command.EndsAt;
    }

    private async Task EnsureCategoryExistsAsync(int? categoryId, CancellationToken cancellationToken)
    {
        if (categoryId is not null
            && !await db.ProductCategories.AnyAsync(c => c.Id == categoryId.Value, cancellationToken))
        {
            throw new ApplicationNotFoundException($"Store category '{categoryId}' was not found.");
        }
    }

    private async Task<StoreBanner> FindAsync(int id, CancellationToken cancellationToken) =>
        await db.StoreBanners.FirstOrDefaultAsync(b => b.Id == id, cancellationToken)
        ?? throw new ApplicationNotFoundException($"Store banner '{id}' was not found.");

    private Task RequireAccessAsync(StoreBanner entity, string action, CancellationToken cancellationToken) =>
        accessPolicyEvaluator.RequireAccessAsync(entity, Resource, action, "store resource", cancellationToken);
}
