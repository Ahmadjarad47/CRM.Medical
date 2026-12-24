using CRM.Medical.API.Contracts.Admin.Store;
using CRM.Medical.Application.Features.Store.Commands.CreateStoreCategory;
using CRM.Medical.Application.Features.Store.Commands.DeleteStoreCategory;
using CRM.Medical.Application.Features.Store.Commands.UpdateStoreCategory;
using CRM.Medical.Application.Features.Store.DTOs;
using CRM.Medical.Application.Features.Store.Queries.GetStoreCategory;
using CRM.Medical.Application.Features.Store.Queries.ListStoreCategories;
using Microsoft.AspNetCore.Authorization;

namespace CRM.Medical.API.Controllers.Store;

[ApiController]
[Route("api/store")]
[Tags("Store")]
public sealed class StoreCategoriesController(ISender mediator) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet("categories")]
    [ProducesResponseType(typeof(IReadOnlyList<ProductCategoryDto>), StatusCodes.Status200OK)]
    public Task<IReadOnlyList<ProductCategoryDto>> Categories(
        [FromQuery] bool includeInactive = false,
        CancellationToken ct = default) =>
        mediator.Send(new ListStoreCategoriesQuery(!includeInactive), ct);

    [AllowAnonymous]
    [HttpGet("categories/{id:int}")]
    [ProducesResponseType(typeof(ProductCategoryDto), StatusCodes.Status200OK)]
    public Task<ProductCategoryDto> Category(
        int id,
        [FromQuery] bool includeInactive = false,
        CancellationToken ct = default) =>
        mediator.Send(new GetStoreCategoryQuery(id, !includeInactive), ct);

    [Authorize]
    [HttpPost("categories")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(ProductCategoryDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateCategory(
        [FromForm] SaveProductCategoryRequest request,
        CancellationToken ct)
    {
        var dto = await mediator.Send(new CreateStoreCategoryCommand(
            request.NameAr,
            request.NameEn,
            request.Description,
            request.Image,
            request.ParentCategoryId,
            request.DisplayOrder,
            request.IsActive), ct);
        return StatusCode(StatusCodes.Status201Created, dto);
    }

    [Authorize]
    [HttpPut("categories/{id:int}")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(ProductCategoryDto), StatusCodes.Status200OK)]
    public async Task<ProductCategoryDto> UpdateCategory(
        int id,
        [FromForm] SaveProductCategoryRequest request,
        CancellationToken ct)
    {
        return await mediator.Send(new UpdateStoreCategoryCommand(
            id,
            request.NameAr,
            request.NameEn,
            request.Description,
            request.Image,
            request.ParentCategoryId,
            request.DisplayOrder,
            request.IsActive), ct);
    }

    [Authorize]
    [HttpDelete("categories/{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteCategory(int id, CancellationToken ct)
    {
        await mediator.Send(new DeleteStoreCategoryCommand(id), ct);
        return NoContent();
    }
}
