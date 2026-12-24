using CRM.Medical.Application.Features.Store.DTOs;
using CRM.Medical.Application.Features.Store.Queries.GetStoreCategoryPage;
using CRM.Medical.Application.Features.Store.Queries.GetStoreHome;
using Microsoft.AspNetCore.Authorization;

namespace CRM.Medical.API.Controllers.Store;

[ApiController]
[Route("api/store")]
[Tags("Store")]
public sealed class StoreController(ISender mediator) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet("home")]
    [ProducesResponseType(typeof(StoreHomeDto), StatusCodes.Status200OK)]
    public Task<StoreHomeDto> Home(CancellationToken ct) =>
        mediator.Send(new GetStoreHomeQuery(), ct);

    [AllowAnonymous]
    [HttpGet("categories/{id:int}/page")]
    [ProducesResponseType(typeof(CategoryPageDto), StatusCodes.Status200OK)]
    public Task<CategoryPageDto> CategoryPage(int id, CancellationToken ct) =>
        mediator.Send(new GetStoreCategoryPageQuery(id), ct);
}
