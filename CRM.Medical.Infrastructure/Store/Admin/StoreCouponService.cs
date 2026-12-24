using CRM.Medical.Application.Authorization;
using CRM.Medical.Application.Exceptions;
using CRM.Medical.Application.Features.Store.Commands.SaveStoreCoupon;
using CRM.Medical.Application.Features.Store.DTOs;
using CRM.Medical.Application.Features.Store.Services;
using CRM.Medical.Domain.Entities.Store;
using CRM.Medical.Infrastructure.Common;
using CRM.Medical.Infrastructure.Persistence;
using CRM.Medical.Infrastructure.Store.Mapping;
using CRM.Medical.Infrastructure.Store.Rules;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.Store;

public sealed class StoreCouponService(
    MedicalDbContext db,
    IAccessPolicyEvaluator accessPolicyEvaluator) : IStoreCouponService
{
    private const string Resource = "store_coupons";

    public async Task<IReadOnlyList<CouponDto>> ListAsync(CancellationToken cancellationToken)
    {
        var query = await accessPolicyEvaluator.ApplyAsync(db.Coupons.AsNoTracking(), Resource, "read", cancellationToken);
        return await query
            .OrderBy(c => c.Code)
            .Select(c => StoreCatalogMapping.MapCoupon(c))
            .ToListAsync(cancellationToken);
    }

    public async Task<CouponDto> CreateAsync(SaveStoreCouponCommand command, CancellationToken cancellationToken)
    {
        var code = await ValidateAsync(command, exceptId: null, cancellationToken);
        var entity = new Coupon();
        Apply(entity, command, code);

        await RequireAccessAsync(entity, "create", cancellationToken);
        db.Coupons.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return StoreCatalogMapping.MapCoupon(entity);
    }

    public async Task<CouponDto> UpdateAsync(int id, SaveStoreCouponCommand command, CancellationToken cancellationToken)
    {
        var code = await ValidateAsync(command, id, cancellationToken);
        var entity = await FindAsync(id, cancellationToken);
        await RequireAccessAsync(entity, "update", cancellationToken);

        Apply(entity, command, code);
        await db.SaveChangesAsync(cancellationToken);
        return StoreCatalogMapping.MapCoupon(entity);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await FindAsync(id, cancellationToken);
        await RequireAccessAsync(entity, "delete", cancellationToken);

        // Keep historical order coupon links intact; inactive coupons can no longer be applied.
        if (await db.StoreOrders.AnyAsync(o => o.CouponId == id, cancellationToken))
            entity.IsActive = false;
        else
            db.Coupons.Remove(entity);

        await db.SaveChangesAsync(cancellationToken);
    }

    /// <summary>Validates the coupon and returns its normalized, unique code.</summary>
    private async Task<string> ValidateAsync(SaveStoreCouponCommand command, int? exceptId, CancellationToken cancellationToken)
    {
        CouponRules.ValidateCouponShape(
            command.DiscountType,
            command.Amount,
            command.MinimumSubtotal,
            command.MaximumDiscountAmount,
            command.StartsAt,
            command.ExpiresAt);

        var code = CouponRules.NormalizeCouponCode(command.Code);
        if (await db.Coupons.AnyAsync(c => c.Code == code && (exceptId == null || c.Id != exceptId), cancellationToken))
            throw new ApplicationConflictException("Coupon code already exists.");
        return code;
    }

    private static void Apply(Coupon entity, SaveStoreCouponCommand command, string normalizedCode)
    {
        entity.Code = normalizedCode;
        entity.DiscountType = command.DiscountType;
        entity.Amount = command.Amount;
        entity.MinimumSubtotal = command.MinimumSubtotal;
        entity.MaximumDiscountAmount = command.MaximumDiscountAmount;
        entity.StartsAt = command.StartsAt;
        entity.ExpiresAt = command.ExpiresAt;
        entity.IsActive = command.IsActive;
    }

    private async Task<Coupon> FindAsync(int id, CancellationToken cancellationToken) =>
        await db.Coupons.FirstOrDefaultAsync(c => c.Id == id, cancellationToken)
        ?? throw new ApplicationNotFoundException($"Coupon '{id}' was not found.");

    private Task RequireAccessAsync(Coupon entity, string action, CancellationToken cancellationToken) =>
        accessPolicyEvaluator.RequireAccessAsync(entity, Resource, action, "store resource", cancellationToken);
}
