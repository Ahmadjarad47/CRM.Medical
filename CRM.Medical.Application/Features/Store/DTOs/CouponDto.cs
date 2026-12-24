using CRM.Medical.Domain.Enums;

namespace CRM.Medical.Application.Features.Store.DTOs;

public sealed record CouponDto(
    int Id,
    string Code,
    DiscountType DiscountType,
    decimal Amount,
    decimal? MinimumSubtotal,
    decimal? MaximumDiscountAmount,
    DateTime? StartsAt,
    DateTime? ExpiresAt,
    bool IsActive);
