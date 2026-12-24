using CRM.Medical.API.Contracts.Admin.Store;
using CRM.Medical.Application.Features.Store.Commands.UpdateStoreSettings;
using CRM.Medical.Application.Features.Store.DTOs;
using CRM.Medical.Application.Features.Store.Queries.GetStoreSettings;
using Microsoft.AspNetCore.Authorization;

namespace CRM.Medical.API.Controllers.Store;

[ApiController]
[Route("api/store")]
[Tags("Store")]
public sealed class StoreSettingsController(ISender mediator) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet("settings")]
    [ProducesResponseType(typeof(StoreSettingDto), StatusCodes.Status200OK)]
    public Task<StoreSettingDto> GetSettings(CancellationToken ct) =>
        mediator.Send(new GetStoreSettingsQuery(), ct);

    [Authorize]
    [HttpPut("settings")]
    [ProducesResponseType(typeof(StoreSettingDto), StatusCodes.Status200OK)]
    public Task<StoreSettingDto> UpdateSettings([FromBody] UpdateStoreSettingsRequest request, CancellationToken ct) =>
        mediator.Send(new UpdateStoreSettingsCommand(new StoreSettingDto(
            0,
            request.AnnouncementHeader,
            request.ServiceTitle,
            request.ServiceDescription,
            request.DeliveryFee,
            request.DeliveryDurationText,
            request.CashOnDeliveryEnabled,
            request.OnlinePaymentEnabled)), ct);
}
