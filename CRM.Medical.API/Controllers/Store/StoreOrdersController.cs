using CRM.Medical.API.Contracts.Admin.Store;
using CRM.Medical.API.Contracts.Common;
using CRM.Medical.API.Extensions;
using CRM.Medical.Application.Common.Responses;
using CRM.Medical.Application.Features.Store.Commands.UpdateStoreOrderStatus;
using CRM.Medical.Application.Features.Store.DTOs;
using CRM.Medical.Application.Features.Store.Queries.GetMyStoreOrder;
using CRM.Medical.Application.Features.Store.Queries.GetStoreOrder;
using CRM.Medical.Application.Features.Store.Queries.ListMyStoreOrders;
using CRM.Medical.Application.Features.Store.Queries.ListStoreOrders;
using CRM.Medical.Domain.Enums;
using Microsoft.AspNetCore.Authorization;

namespace CRM.Medical.API.Controllers.Store;

[ApiController]
[Route("api/store")]
[Tags("Store")]
public sealed class StoreOrdersController(ISender mediator) : ControllerBase
{
    [Authorize]
    [HttpGet("orders/my")]
    [ProducesResponseType(typeof(PagedResult<StoreOrderDto>), StatusCodes.Status200OK)]
    public Task<PagedResult<StoreOrderDto>> MyOrders(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default) =>
        mediator.Send(new ListMyStoreOrdersQuery(User.GetRequiredUserId(), page, pageSize), ct);

    [Authorize]
    [HttpGet("orders/my/{id:int}")]
    [ProducesResponseType(typeof(StoreOrderDetailsDto), StatusCodes.Status200OK)]
    public Task<StoreOrderDetailsDto> MyOrder(int id, CancellationToken ct) =>
        mediator.Send(new GetMyStoreOrderQuery(User.GetRequiredUserId(), id), ct);

    [Authorize]
    [HttpGet("orders")]
    [ProducesResponseType(typeof(PagedResult<StoreOrderDto>), StatusCodes.Status200OK)]
    public Task<PagedResult<StoreOrderDto>> Orders(
        [FromQuery] PagedSearchRequest request,
        [FromQuery] StoreOrderStatus? status,
        CancellationToken ct) =>
        mediator.Send(new ListStoreOrdersQuery(request.Page, request.PageSize, request.Search, status), ct);

    [Authorize]
    [HttpGet("orders/{id:int}")]
    [ProducesResponseType(typeof(StoreOrderDetailsDto), StatusCodes.Status200OK)]
    public Task<StoreOrderDetailsDto> Order(int id, CancellationToken ct) =>
        mediator.Send(new GetStoreOrderQuery(id), ct);

    [Authorize]
    [HttpPut("orders/{id:int}/status")]
    [ProducesResponseType(typeof(StoreOrderDetailsDto), StatusCodes.Status200OK)]
    public Task<StoreOrderDetailsDto> UpdateOrderStatus(int id, [FromBody] UpdateStoreOrderStatusRequest request, CancellationToken ct) =>
        mediator.Send(new UpdateStoreOrderStatusCommand(id, request.Status), ct);
}
