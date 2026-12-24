using CRM.Medical.API.Contracts.Admin.Store;
using CRM.Medical.Application.Features.Store.Commands.DeleteStoreBanner;
using CRM.Medical.Application.Features.Store.Commands.SaveStoreBanner;
using CRM.Medical.Application.Features.Store.DTOs;
using CRM.Medical.Application.Features.Store.Queries.ListStoreBanners;
using Microsoft.AspNetCore.Authorization;

namespace CRM.Medical.API.Controllers.Store;

[ApiController]
[Route("api/store")]
[Tags("Store")]
public sealed class StoreBannersController(ISender mediator) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet("banners")]
    [ProducesResponseType(typeof(IReadOnlyList<StoreBannerDto>), StatusCodes.Status200OK)]
    public Task<IReadOnlyList<StoreBannerDto>> Banners(CancellationToken ct) =>
        mediator.Send(new ListStoreBannersQuery(), ct);

    [Authorize]
    [HttpPost("banners")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(StoreBannerDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateBanner(
        [FromForm] SaveStoreBannerRequest request,
        CancellationToken ct)
    {
        var dto = await mediator.Send(ToSaveBannerCommand(null, request), ct);
        return StatusCode(StatusCodes.Status201Created, dto);
    }

    [Authorize]
    [HttpPut("banners/{id:int}")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(StoreBannerDto), StatusCodes.Status200OK)]
    public async Task<StoreBannerDto> UpdateBanner(
        int id,
        [FromForm] SaveStoreBannerRequest request,
        CancellationToken ct)
    {
        return await mediator.Send(ToSaveBannerCommand(id, request), ct);
    }

    [Authorize]
    [HttpDelete("banners/{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteBanner(int id, CancellationToken ct)
    {
        await mediator.Send(new DeleteStoreBannerCommand(id), ct);
        return NoContent();
    }

    private static SaveStoreBannerCommand ToSaveBannerCommand(int? id, SaveStoreBannerRequest request) =>
        new(
            id,
            request.Title,
            request.Image,
            request.LinkUrl,
            request.Location,
            request.CategoryId,
            request.DisplayOrder,
            request.IsActive,
            request.StartsAt,
            request.EndsAt);
}
