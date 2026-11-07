using CRM.Medical.API.Extensions;
using CRM.Medical.Application.Exceptions;
using CRM.Medical.Domain.Entities;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.API.Controllers.User;

[ApiController]
[Authorize]
[Route("api/addresses")]
public sealed class AddressesController(MedicalDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(CancellationToken ct)
    {
        var userId = User.GetRequiredUserId();
        var items = await db.UserAddresses.AsNoTracking().Where(x => x.UserId == userId)
            .OrderByDescending(x => x.IsDefault).ThenBy(x => x.Label).ToListAsync(ct);
        return Ok(items.Select(Map));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] SaveAddressRequest request, CancellationToken ct)
    {
        ValidateCoordinates(request.Latitude, request.Longitude);
        var userId = User.GetRequiredUserId();
        if (request.IsDefault)
            await db.UserAddresses.Where(x => x.UserId == userId).ExecuteUpdateAsync(x => x.SetProperty(a => a.IsDefault, false), ct);
        var entity = new UserAddress
        {
            UserId = userId,
            Label = Required(request.Label, "Label"),
            Address = Required(request.Address, "Address"),
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            IsDefault = request.IsDefault || !await db.UserAddresses.AnyAsync(x => x.UserId == userId, ct)
        };
        db.UserAddresses.Add(entity);
        await db.SaveChangesAsync(ct);
        return Created($"/api/addresses/{entity.Id}", Map(entity));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] SaveAddressRequest request, CancellationToken ct)
    {
        ValidateCoordinates(request.Latitude, request.Longitude);
        var userId = User.GetRequiredUserId();
        var entity = await db.UserAddresses.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId, ct)
            ?? throw new ApplicationNotFoundException("Address not found.");
        if (request.IsDefault)
            await db.UserAddresses.Where(x => x.UserId == userId && x.Id != id).ExecuteUpdateAsync(x => x.SetProperty(a => a.IsDefault, false), ct);
        entity.Label = Required(request.Label, "Label");
        entity.Address = Required(request.Address, "Address");
        entity.Latitude = request.Latitude;
        entity.Longitude = request.Longitude;
        entity.IsDefault = request.IsDefault;
        await db.SaveChangesAsync(ct);
        return Ok(Map(entity));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var userId = User.GetRequiredUserId();
        var entity = await db.UserAddresses.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId, ct)
            ?? throw new ApplicationNotFoundException("Address not found.");
        db.UserAddresses.Remove(entity);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    private static object Map(UserAddress x) => new { id = x.Id.ToString(), x.Label, address = x.Address, lat = x.Latitude, lng = x.Longitude, x.IsDefault };
    private static string Required(string? value, string field) => !string.IsNullOrWhiteSpace(value) ? value.Trim() : throw new ApplicationBadRequestException($"{field} is required.");
    private static void ValidateCoordinates(double latitude, double longitude)
    {
        if (latitude is < -90 or > 90 || longitude is < -180 or > 180)
            throw new ApplicationBadRequestException("Invalid latitude or longitude.");
    }
}

public sealed record SaveAddressRequest(string Label, string Address, double Latitude, double Longitude, bool IsDefault);
