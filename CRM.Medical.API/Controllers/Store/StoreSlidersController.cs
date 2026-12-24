using CRM.Medical.API.Contracts.Admin.Store;
using CRM.Medical.Application.Features.Store.Commands.DeleteStoreSlider;
using CRM.Medical.Application.Features.Store.Commands.SaveStoreSlider;
using CRM.Medical.Application.Features.Store.DTOs;
using CRM.Medical.Application.Features.Store.Queries.ListStoreSliders;
using Microsoft.AspNetCore.Authorization;

namespace CRM.Medical.API.Controllers.Store;

[ApiController]
[Route("api/store")]
[Tags("Store")]
public sealed class StoreSlidersController(ISender mediator) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet("sliders")]
    [ProducesResponseType(typeof(IReadOnlyList<StoreSliderDto>), StatusCodes.Status200OK)]
    public Task<IReadOnlyList<StoreSliderDto>> Sliders(CancellationToken ct) =>
        mediator.Send(new ListStoreSlidersQuery(), ct);

    [Authorize]
    [HttpPost("sliders")]
    [ProducesResponseType(typeof(StoreSliderDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateSlider([FromBody] SaveStoreSliderRequest request, CancellationToken ct)
    {
        var dto = await mediator.Send(new SaveStoreSliderCommand(null, request.Title, request.Type, request.DisplayOrder, request.IsActive, request.ProductIds), ct);
        return StatusCode(StatusCodes.Status201Created, dto);
    }

    [Authorize]
    [HttpPut("sliders/{id:int}")]
    [ProducesResponseType(typeof(StoreSliderDto), StatusCodes.Status200OK)]
    public Task<StoreSliderDto> UpdateSlider(int id, [FromBody] SaveStoreSliderRequest request, CancellationToken ct) =>
        mediator.Send(new SaveStoreSliderCommand(id, request.Title, request.Type, request.DisplayOrder, request.IsActive, request.ProductIds), ct);

    [Authorize]
    [HttpDelete("sliders/{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteSlider(int id, CancellationToken ct)
    {
        await mediator.Send(new DeleteStoreSliderCommand(id), ct);
        return NoContent();
    }
}
