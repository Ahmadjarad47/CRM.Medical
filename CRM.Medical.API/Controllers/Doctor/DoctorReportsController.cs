using CRM.Medical.API.Extensions;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.API.Controllers.Doctor;

[ApiController]
[Authorize]
[Route("api/doctors/{doctorId}/patients")]
public sealed class DoctorReportsController(MedicalDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(string doctorId, [FromQuery] DateOnly? from, [FromQuery] DateOnly? to, CancellationToken ct)
    {
        var actorId = User.GetRequiredUserId();
        if (!User.IsInRole("Admin") && !string.Equals(actorId, doctorId, StringComparison.Ordinal)) return Forbid();
        var query = db.TestRequests.AsNoTracking().Include(x => x.ExternalPatient).Where(x => x.DoctorId == doctorId);
        if (from.HasValue) { var start = from.Value.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc); query = query.Where(x => x.RequestDate >= start); }
        if (to.HasValue) { var end = to.Value.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc); query = query.Where(x => x.RequestDate < end); }
        var source = await query.OrderByDescending(x => x.RequestDate).Select(x => new
        {
            x.Id,
            x.DirectPatientId,
            ExternalPatientName = x.ExternalPatient != null ? x.ExternalPatient.FullName : null,
            x.RequestDate,
            x.TotalAmount
        }).ToListAsync(ct);
        var directPatientIds = source.Where(x => x.DirectPatientId != null).Select(x => x.DirectPatientId!).Distinct().ToList();
        var directPatientNames = await db.Users.AsNoTracking().Where(x => directPatientIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, x => x.FullName, ct);
        var rows = source.Select(x => new
        {
            id = x.Id.ToString(),
            patientName = x.ExternalPatientName
                ?? (x.DirectPatientId is not null && directPatientNames.TryGetValue(x.DirectPatientId, out var name) ? name : "Patient"),
            date = x.RequestDate.ToString("yyyy-MM-dd"),
            amount = x.TotalAmount
        }).ToList();
        return Ok(new { patients = rows, totalAmount = rows.Sum(x => x.amount) });
    }
}
