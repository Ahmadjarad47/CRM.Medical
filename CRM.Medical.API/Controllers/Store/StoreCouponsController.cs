using CRM.Medical.API.Contracts.Admin.Store;
using CRM.Medical.Application.Features.Store.Commands.DeleteStoreCoupon;
using CRM.Medical.Application.Features.Store.Commands.SaveStoreCoupon;
using CRM.Medical.Application.Features.Store.DTOs;
using CRM.Medical.Application.Features.Store.Queries.ListStoreCoupons;
using Microsoft.AspNetCore.Authorization;

namespace CRM.Medical.API.Controllers.Store;

[ApiController]
[Route("api/store")]
[Tags("Store")]
public sealed class StoreCouponsController(ISender mediator) : ControllerBase
{
    [Authorize]
    [HttpGet("coupons")]
    [ProducesResponseType(typeof(IReadOnlyList<CouponDto>), StatusCodes.Status200OK)]
    public Task<IReadOnlyList<CouponDto>> Coupons(CancellationToken ct) =>
        mediator.Send(new ListStoreCouponsQuery(), ct);

    [Authorize]
    [HttpPost("coupons")]
    [ProducesResponseType(typeof(CouponDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateCoupon([FromBody] SaveCouponRequest request, CancellationToken ct)
    {
        var dto = await mediator.Send(ToSaveCouponCommand(null, request), ct);
        return StatusCode(StatusCodes.Status201Created, dto);
    }

    [Authorize]
    [HttpPut("coupons/{id:int}")]
    [ProducesResponseType(typeof(CouponDto), StatusCodes.Status200OK)]
    public Task<CouponDto> UpdateCoupon(int id, [FromBody] SaveCouponRequest request, CancellationToken ct) =>
        mediator.Send(ToSaveCouponCommand(id, request), ct);

    [Authorize]
    [HttpDelete("coupons/{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteCoupon(int id, CancellationToken ct)
    {
        await mediator.Send(new DeleteStoreCouponCommand(id), ct);
        return NoContent();
    }

    private static SaveStoreCouponCommand ToSaveCouponCommand(int? id, SaveCouponRequest request) =>
        new(
            id,
            request.Code,
            request.DiscountType,
            request.Amount,
            request.MinimumSubtotal,
            request.MaximumDiscountAmount,
            request.StartsAt,
            request.ExpiresAt,
            request.IsActive);
}
