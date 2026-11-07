using CRM.Medical.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.API.Controllers.User;

[ApiController]
[AllowAnonymous]
[Route("api/offers")]
public sealed class OffersController(MedicalDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(CancellationToken ct)
    {
        var now = DateTime.UtcNow;
        var rows = await db.SlideCards.AsNoTracking().Where(x => x.IsActive && x.ExpiryDate >= now)
            .OrderBy(x => x.DisplayOrder).ToListAsync(ct);
        return Ok(rows.Select(Map));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id, CancellationToken ct)
    {
        var row = await db.SlideCards.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id && x.IsActive, ct);
        return row is null ? NotFound() : Ok(Map(row));
    }

    private static object Map(Domain.Entities.SlideCard x)
    {
        var discounted = Math.Max(0, x.Price - x.Discount);
        var percent = x.Price <= 0 ? 0 : Math.Round(x.Discount / x.Price * 100, 2);
        return new { id = x.Id.ToString(), name = x.Title, description = x.Description, details = x.Description, originalPrice = x.Price, discountedPrice = discounted, discountPercent = percent, expiryDate = x.ExpiryDate, image = x.ImageUrl, includedTests = Array.Empty<object>() };
    }
}
