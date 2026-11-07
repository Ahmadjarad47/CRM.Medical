using CRM.Medical.Application.Exceptions;
using CRM.Medical.Domain.Entities.Insurance;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.API.Controllers.Insurance;

[ApiController]
[Authorize]
[Route("api/insurance-companies")]
public sealed class InsuranceCompaniesController(MedicalDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(CancellationToken ct) => Ok(await db.InsuranceCompanies
        .AsNoTracking()
        .Where(x => x.IsActive)
        .OrderBy(x => x.Name)
        .Select(x => new InsuranceCompanyDto(x.Id, x.Name, x.IsActive))
        .ToListAsync(ct));
}

[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/admin/insurance-companies")]
public sealed class AdminInsuranceCompaniesController(MedicalDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(CancellationToken ct) => Ok(await db.InsuranceCompanies
        .AsNoTracking().OrderBy(x => x.Name)
        .Select(x => new InsuranceCompanyDto(x.Id, x.Name, x.IsActive)).ToListAsync(ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] SaveInsuranceCompanyRequest request, CancellationToken ct)
    {
        var name = RequiredName(request.Name);
        if (await db.InsuranceCompanies.AnyAsync(x => x.Name.ToLower() == name.ToLower(), ct))
            throw new ApplicationBadRequestException("An insurance company with this name already exists.");
        var entity = new InsuranceCompany { Name = name, IsActive = request.IsActive };
        db.InsuranceCompanies.Add(entity);
        await db.SaveChangesAsync(ct);
        return Created($"/api/admin/insurance-companies/{entity.Id}", new InsuranceCompanyDto(entity.Id, entity.Name, entity.IsActive));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] SaveInsuranceCompanyRequest request, CancellationToken ct)
    {
        var entity = await db.InsuranceCompanies.FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new ApplicationNotFoundException("Insurance company not found.");
        entity.Name = RequiredName(request.Name);
        entity.IsActive = request.IsActive;
        await db.SaveChangesAsync(ct);
        return Ok(new InsuranceCompanyDto(entity.Id, entity.Name, entity.IsActive));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = await db.InsuranceCompanies.FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new ApplicationNotFoundException("Insurance company not found.");
        db.InsuranceCompanies.Remove(entity);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    private static string RequiredName(string? name) => !string.IsNullOrWhiteSpace(name)
        ? name.Trim()
        : throw new ApplicationBadRequestException("Company name is required.");
}

public sealed record InsuranceCompanyDto(int Id, string Name, bool IsActive);
public sealed record SaveInsuranceCompanyRequest(string Name, bool IsActive);
