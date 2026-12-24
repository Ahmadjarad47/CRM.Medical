using CRM.Medical.Application.Authorization;
using CRM.Medical.Application.Common.Responses;
using CRM.Medical.Application.Exceptions;
using CRM.Medical.Application.Features.Store.DTOs;
using CRM.Medical.Application.Features.Store.Services;
using CRM.Medical.Domain.Entities.Store;
using CRM.Medical.Domain.Enums;
using CRM.Medical.Infrastructure.Common;
using CRM.Medical.Infrastructure.Persistence;
using CRM.Medical.Infrastructure.Store.Mapping;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.Store;

public sealed class StoreOrderService(
    MedicalDbContext db,
    IAccessPolicyEvaluator accessPolicyEvaluator) : IStoreOrderService
{
    public async Task<PagedResult<StoreOrderDto>> ListMyOrdersAsync(
        string labClientId,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var query = db.StoreOrders.AsNoTracking().Where(o => o.LabClientId == labClientId);
        return await query
            .OrderByDescending(o => o.OrderedAt)
            .ToPagedResultAsync(page, pageSize, StoreOrderMapping.MapOrder, cancellationToken);
    }

    public async Task<StoreOrderDetailsDto> GetMyOrderAsync(
        string labClientId,
        int id,
        CancellationToken cancellationToken)
    {
        var order = await OrderDetailsQuery()
            .FirstOrDefaultAsync(o => o.Id == id && o.LabClientId == labClientId, cancellationToken)
            ?? throw new ApplicationNotFoundException($"Store order '{id}' was not found.");

        return StoreOrderMapping.MapOrderDetails(order);
    }

    public async Task<PagedResult<StoreOrderDto>> ListOrdersAsync(
        int page,
        int pageSize,
        string? search,
        StoreOrderStatus? status,
        CancellationToken cancellationToken)
    {
        var query = db.StoreOrders.AsNoTracking().AsQueryable();
        query = await accessPolicyEvaluator.ApplyAsync(query, "store_orders", "read", cancellationToken);
        if (status is not null)
            query = query.Where(o => o.Status == status.Value);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(o =>
                o.OrderNumber.ToLower().Contains(term) ||
                o.LabClientId.ToLower().Contains(term) ||
                (o.CouponCodeSnapshot != null && o.CouponCodeSnapshot.ToLower().Contains(term)));
        }

        return await query
            .OrderByDescending(o => o.OrderedAt)
            .ToPagedResultAsync(page, pageSize, StoreOrderMapping.MapOrder, cancellationToken);
    }

    public async Task<StoreOrderDetailsDto> GetOrderAsync(int id, CancellationToken cancellationToken)
    {
        var query = await accessPolicyEvaluator.ApplyAsync(OrderDetailsQuery(), "store_orders", "read", cancellationToken);
        var order = await query
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken)
            ?? throw new ApplicationNotFoundException($"Store order '{id}' was not found.");

        return StoreOrderMapping.MapOrderDetails(order);
    }

    public async Task<StoreOrderDetailsDto> UpdateStatusAsync(
        int id,
        StoreOrderStatus status,
        CancellationToken cancellationToken)
    {
        var order = await db.StoreOrders
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken)
            ?? throw new ApplicationNotFoundException($"Store order '{id}' was not found.");

        await accessPolicyEvaluator.RequireAccessAsync(order, "store_orders", "update", "store resource", cancellationToken);
        order.Status = status;
        await db.SaveChangesAsync(cancellationToken);
        return await GetOrderAsync(id, cancellationToken);
    }

    private IQueryable<StoreOrder> OrderDetailsQuery() =>
        db.StoreOrders.AsNoTracking()
            .Include(o => o.Items.OrderBy(i => i.Id));
}
