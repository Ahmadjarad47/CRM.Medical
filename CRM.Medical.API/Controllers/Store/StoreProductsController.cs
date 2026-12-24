using CRM.Medical.API.Contracts.Admin.Store;
using CRM.Medical.API.Contracts.Common;
using CRM.Medical.Application.Common.Responses;
using CRM.Medical.Application.Features.Store.Commands.DeleteStoreProduct;
using CRM.Medical.Application.Features.Store.Commands.SaveStoreProduct;
using CRM.Medical.Application.Features.Store.DTOs;
using CRM.Medical.Application.Features.Store.Queries.GetStoreProduct;
using CRM.Medical.Application.Features.Store.Queries.ListStoreProducts;
using Microsoft.AspNetCore.Authorization;

namespace CRM.Medical.API.Controllers.Store;

[ApiController]
[Route("api/store")]
[Tags("Store")]
public sealed class StoreProductsController(ISender mediator) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet("products")]
    [ProducesResponseType(typeof(PagedResult<ProductCardDto>), StatusCodes.Status200OK)]
    public Task<PagedResult<ProductCardDto>> Products(
        [FromQuery] PagedSearchRequest request,
        [FromQuery] int? categoryId,
        [FromQuery] bool includeInactive = false,
        CancellationToken ct = default) =>
        mediator.Send(new ListStoreProductsQuery(request.Page, request.PageSize, request.Search, categoryId, !includeInactive), ct);

    [AllowAnonymous]
    [HttpGet("products/{id:int}")]
    [ProducesResponseType(typeof(ProductDetailsDto), StatusCodes.Status200OK)]
    public Task<ProductDetailsDto> Product(
        int id,
        [FromQuery] bool includeInactive = false,
        CancellationToken ct = default) =>
        mediator.Send(new GetStoreProductQuery(id, !includeInactive), ct);

    [Authorize]
    [HttpPost("products")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(ProductDetailsDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateProduct(
        [FromForm] SaveProductRequest request,
        CancellationToken ct)
    {
        var dto = await mediator.Send(ToSaveProductCommand(null, request), ct);
        return StatusCode(StatusCodes.Status201Created, dto);
    }

    [Authorize]
    [HttpPut("products/{id:int}")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(ProductDetailsDto), StatusCodes.Status200OK)]
    public async Task<ProductDetailsDto> UpdateProduct(
        int id,
        [FromForm] SaveProductRequest request,
        CancellationToken ct)
    {
        return await mediator.Send(ToSaveProductCommand(id, request), ct);
    }

    [Authorize]
    [HttpDelete("products/{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteProduct(int id, CancellationToken ct)
    {
        await mediator.Send(new DeleteStoreProductCommand(id), ct);
        return NoContent();
    }

    private static SaveStoreProductCommand ToSaveProductCommand(int? id, SaveProductRequest request) =>
        new(
            id,
            request.CategoryId,
            request.NameAr,
            request.NameEn,
            request.Description,
            request.Image,
            request.SaleUnit,
            request.Price,
            request.DiscountPrice,
            request.TopBadge,
            request.DisplayOrder,
            request.IsRecommended,
            request.IsBestSeller,
            request.IsActive);
}
