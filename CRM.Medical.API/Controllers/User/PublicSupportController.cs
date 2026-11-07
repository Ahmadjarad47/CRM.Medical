using CRM.Medical.Domain.Entities;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.API.Controllers.User;

[ApiController]
public sealed class PublicSupportController(MedicalDbContext db) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet("api/settings/contact")]
    public async Task<IActionResult> Settings(CancellationToken ct)
    {
        var x = await db.ContactSettings.AsNoTracking().OrderBy(x => x.Id).FirstOrDefaultAsync(ct);
        return Ok(x is null ? new { } : new { x.Phone, x.Email, x.Address, x.Whatsapp, x.Facebook, x.Instagram, x.Twitter });
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("api/settings/contact")]
    public async Task<IActionResult> UpdateSettings([FromBody] ContactSettingsRequest request, CancellationToken ct)
    {
        var x = await db.ContactSettings.OrderBy(x => x.Id).FirstOrDefaultAsync(ct) ?? new ContactSetting();
        x.Phone = Clean(request.Phone); x.Email = Clean(request.Email); x.Address = Clean(request.Address);
        x.Whatsapp = Clean(request.Whatsapp); x.Facebook = Clean(request.Facebook);
        x.Instagram = Clean(request.Instagram); x.Twitter = Clean(request.Twitter);
        if (x.Id == 0) db.ContactSettings.Add(x);
        await db.SaveChangesAsync(ct);
        return Ok(x);
    }

    [AllowAnonymous]
    [HttpPost("api/contact")]
    public async Task<IActionResult> Contact([FromBody] ContactMessageRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.Message))
            return BadRequest(new { message = "Name and message are required." });
        var x = new ContactMessage { Name = request.Name.Trim(), Email = Clean(request.Email), Phone = Clean(request.Phone), Message = request.Message.Trim() };
        db.ContactMessages.Add(x);
        await db.SaveChangesAsync(ct);
        return Ok(new { messageId = x.Id, message = "Message received." });
    }

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}

public sealed record ContactSettingsRequest(string? Phone, string? Email, string? Address, string? Whatsapp, string? Facebook, string? Instagram, string? Twitter);
public sealed record ContactMessageRequest(string Name, string Message, string? Email, string? Phone);
