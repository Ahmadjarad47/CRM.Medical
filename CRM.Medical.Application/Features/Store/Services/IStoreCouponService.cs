using CRM.Medical.Application.Features.Store.Commands.SaveStoreCoupon;
using CRM.Medical.Application.Features.Store.DTOs;

namespace CRM.Medical.Application.Features.Store.Services;

public interface IStoreCouponService
{
    Task<IReadOnlyList<CouponDto>> ListAsync(CancellationToken cancellationToken);
    Task<CouponDto> CreateAsync(SaveStoreCouponCommand command, CancellationToken cancellationToken);
    Task<CouponDto> UpdateAsync(int id, SaveStoreCouponCommand command, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
