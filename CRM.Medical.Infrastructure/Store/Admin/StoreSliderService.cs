using CRM.Medical.Application.Authorization;
using CRM.Medical.Application.Exceptions;
using CRM.Medical.Application.Features.Store.Commands.SaveStoreSlider;
using CRM.Medical.Application.Features.Store.DTOs;
using CRM.Medical.Application.Features.Store.Services;
using CRM.Medical.Domain.Entities.Store;
using CRM.Medical.Infrastructure.Common;
using CRM.Medical.Infrastructure.Persistence;
using CRM.Medical.Infrastructure.Store.Mapping;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.Store;

public sealed class StoreSliderService(
    MedicalDbContext db,
    IAccessPolicyEvaluator accessPolicyEvaluator) : IStoreSliderService
{
    private const string Resource = "store_sliders";

    public async Task<IReadOnlyList<StoreSliderDto>> ListAsync(CancellationToken cancellationToken)
    {
        var query = await accessPolicyEvaluator.ApplyAsync(db.StoreSliders.AsNoTracking(), Resource, "read", cancellationToken);
        var sliders = await query
            .Include(s => s.Products.OrderBy(sp => sp.DisplayOrder))
            .ThenInclude(sp => sp.Product)
            .OrderBy(s => s.DisplayOrder)
            .ToListAsync(cancellationToken);

        return sliders.Select(StoreCatalogMapping.MapSlider).ToList();
    }

    public async Task<StoreSliderDto> CreateAsync(SaveStoreSliderCommand command, CancellationToken cancellationToken)
    {
        await EnsureProductsExistAsync(command.ProductIds, cancellationToken);
        var entity = new StoreSlider();
        Apply(entity, command);

        await RequireAccessAsync(entity, "create", cancellationToken);
        db.StoreSliders.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return (await ListAsync(cancellationToken)).First(s => s.Id == entity.Id);
    }

    public async Task<StoreSliderDto> UpdateAsync(int id, SaveStoreSliderCommand command, CancellationToken cancellationToken)
    {
        await EnsureProductsExistAsync(command.ProductIds, cancellationToken);
        var entity = await db.StoreSliders.Include(s => s.Products)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken)
            ?? throw NotFound(id);

        await RequireAccessAsync(entity, "update", cancellationToken);
        db.StoreSliderProducts.RemoveRange(entity.Products);
        entity.Products.Clear();
        Apply(entity, command);

        await db.SaveChangesAsync(cancellationToken);
        return (await ListAsync(cancellationToken)).First(s => s.Id == entity.Id);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await db.StoreSliders.FirstOrDefaultAsync(s => s.Id == id, cancellationToken)
            ?? throw NotFound(id);
        await RequireAccessAsync(entity, "delete", cancellationToken);
        db.StoreSliders.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
    }

    private static void Apply(StoreSlider entity, SaveStoreSliderCommand command)
    {
        entity.Title = command.Title.Trim();
        entity.Type = command.Type;
        entity.DisplayOrder = command.DisplayOrder;
        entity.IsActive = command.IsActive;

        foreach (var (index, productId) in command.ProductIds.Distinct().Index())
            entity.Products.Add(new StoreSliderProduct { ProductId = productId, DisplayOrder = index });
    }

    private async Task EnsureProductsExistAsync(IReadOnlyList<int> productIds, CancellationToken cancellationToken)
    {
        if (productIds.Count == 0)
            return;

        var distinctIds = productIds.Distinct().ToList();
        var found = await db.Products.CountAsync(p => distinctIds.Contains(p.Id), cancellationToken);
        if (found != distinctIds.Count)
            throw new ApplicationBadRequestException("One or more products were not found.");
    }

    private Task RequireAccessAsync(StoreSlider entity, string action, CancellationToken cancellationToken) =>
        accessPolicyEvaluator.RequireAccessAsync(entity, Resource, action, "store resource", cancellationToken);

    private static ApplicationNotFoundException NotFound(int id) => new($"Store slider '{id}' was not found.");
}
