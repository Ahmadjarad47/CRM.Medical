using CRM.Medical.API.Contracts.Store;
using CRM.Medical.API.Extensions;
using CRM.Medical.Application.Features.Store.Commands.AddStoreCartItem;
using CRM.Medical.Application.Features.Store.Commands.ApplyStoreCoupon;
using CRM.Medical.Application.Features.Store.Commands.RemoveStoreCartItem;
using CRM.Medical.Application.Features.Store.Commands.RemoveStoreCoupon;
using CRM.Medical.Application.Features.Store.Commands.StoreCheckout;
using CRM.Medical.Application.Features.Store.Commands.UpdateStoreCartItem;
using CRM.Medical.Application.Features.Store.DTOs;
using CRM.Medical.Application.Features.Store.Queries.GetStoreCart;
using Microsoft.AspNetCore.Authorization;

namespace CRM.Medical.API.Controllers.Store;

[ApiController]
[Route("api/store")]
[Tags("Store")]
public sealed class StoreCartController(ISender mediator) : ControllerBase
{
    [Authorize]
    [HttpGet("cart")]
    [ProducesResponseType(typeof(CartDto), StatusCodes.Status200OK)]
    public Task<CartDto> GetCart(CancellationToken ct) =>
        mediator.Send(new GetStoreCartQuery(User.GetRequiredUserId()), ct);

    [Authorize]
    [HttpPost("cart/items")]
    [ProducesResponseType(typeof(CartDto), StatusCodes.Status200OK)]
    public Task<CartDto> AddCartItem([FromBody] AddCartItemRequest request, CancellationToken ct) =>
        mediator.Send(new AddStoreCartItemCommand(User.GetRequiredUserId(), request.ProductId, request.Quantity), ct);

    [Authorize]
    [HttpPut("cart/items/{id:int}")]
    [ProducesResponseType(typeof(CartDto), StatusCodes.Status200OK)]
    public Task<CartDto> UpdateCartItem(int id, [FromBody] UpdateCartItemRequest request, CancellationToken ct) =>
        mediator.Send(new UpdateStoreCartItemCommand(User.GetRequiredUserId(), id, request.Quantity), ct);

    [Authorize]
    [HttpDelete("cart/items/{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RemoveCartItem(int id, CancellationToken ct)
    {
        await mediator.Send(new RemoveStoreCartItemCommand(User.GetRequiredUserId(), id), ct);
        return NoContent();
    }

    [Authorize]
    [HttpPost("cart/apply-coupon")]
    [ProducesResponseType(typeof(CartDto), StatusCodes.Status200OK)]
    public Task<CartDto> ApplyCoupon([FromBody] ApplyCouponRequest request, CancellationToken ct) =>
        mediator.Send(new ApplyStoreCouponCommand(User.GetRequiredUserId(), request.Code), ct);

    [Authorize]
    [HttpDelete("cart/coupon")]
    [ProducesResponseType(typeof(CartDto), StatusCodes.Status200OK)]
    public Task<CartDto> RemoveCoupon(CancellationToken ct) =>
        mediator.Send(new RemoveStoreCouponCommand(User.GetRequiredUserId()), ct);

    [Authorize]
    [HttpPost("checkout")]
    [ProducesResponseType(typeof(StoreOrderDetailsDto), StatusCodes.Status200OK)]
    public Task<StoreOrderDetailsDto> Checkout([FromBody] CheckoutRequest request, CancellationToken ct) =>
        mediator.Send(new StoreCheckoutCommand(User.GetRequiredUserId(), request.PaymentMethod, request.Notes), ct);
}
