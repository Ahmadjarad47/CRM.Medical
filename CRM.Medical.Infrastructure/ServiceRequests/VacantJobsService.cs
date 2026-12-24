using CRM.Medical.Application.Authorization;
using CRM.Medical.Application.Common.Queries;
using CRM.Medical.Application.Common.Responses;
using CRM.Medical.Application.Exceptions;
using CRM.Medical.Application.Features.ServiceRequests.CQRS;
using CRM.Medical.Application.Features.ServiceRequests.DTOs;
using CRM.Medical.Application.Features.ServiceRequests.Services;
using CRM.Medical.Domain.Entities.ServiceRequests;
using CRM.Medical.Infrastructure.Common;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.ServiceRequests;

public sealed class VacantJobsService(
    MedicalDbContext db,
    IAccessPolicyEvaluator accessPolicyEvaluator) : IVacantJobsService
{
    public async Task<PagedResult<VacantJobDto>> ListAsync(
        int page,
        int pageSize,
        bool includeInactive,
        CancellationToken cancellationToken)
    {
        var (normalizedPage, normalizedPageSize) = PaginationDefaults.Normalize(page, pageSize);
        IQueryable<VacantJob> query = db.VacantJobs.AsNoTracking();
        query = includeInactive
            ? await accessPolicyEvaluator.ApplyAsync(query, "vacant_jobs", "read", cancellationToken)
            : query.Where(j => j.IsActive);

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(j => j.SortOrder)
            .ThenByDescending(j => j.CreatedAt)
            .ApplyPagination(normalizedPage, normalizedPageSize)
            .Select(j => ServiceRequestMapping.MapVacantJob(j))
            .ToListAsync(cancellationToken);

        return new PagedResult<VacantJobDto>
        {
            Items = items,
            Page = normalizedPage,
            PageSize = normalizedPageSize,
            TotalCount = total
        };
    }

    public async Task<VacantJobDto> GetByIdAsync(
        int id,
        bool includeInactive,
        CancellationToken cancellationToken)
    {
        IQueryable<VacantJob> query = db.VacantJobs.AsNoTracking();
        query = includeInactive
            ? await accessPolicyEvaluator.ApplyAsync(query, "vacant_jobs", "read", cancellationToken)
            : query.Where(j => j.IsActive);

        var job = await query.FirstOrDefaultAsync(j => j.Id == id, cancellationToken)
            ?? throw new ApplicationNotFoundException($"Vacant job '{id}' was not found.");
        return ServiceRequestMapping.MapVacantJob(job);
    }

    public async Task<VacantJobDto> CreateAsync(SaveVacantJobCommand command, CancellationToken cancellationToken)
    {
        var entity = new VacantJob
        {
            TitleAr = InputGuard.Required(command.TitleAr, "Arabic title"),
            TitleEn = InputGuard.Required(command.TitleEn, "English title"),
            DescriptionAr = InputGuard.TrimToNull(command.DescriptionAr),
            DescriptionEn = InputGuard.TrimToNull(command.DescriptionEn),
            IsActive = command.IsActive,
            SortOrder = command.SortOrder
        };

        await accessPolicyEvaluator.RequireAccessAsync(entity, "vacant_jobs", "create", "resource", cancellationToken);
        db.VacantJobs.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return ServiceRequestMapping.MapVacantJob(entity);
    }

    public async Task<VacantJobDto> UpdateAsync(int id, SaveVacantJobCommand command, CancellationToken cancellationToken)
    {
        var entity = await db.VacantJobs.FirstOrDefaultAsync(j => j.Id == id, cancellationToken)
            ?? throw new ApplicationNotFoundException($"Vacant job '{id}' was not found.");
        await accessPolicyEvaluator.RequireAccessAsync(entity, "vacant_jobs", "update", "resource", cancellationToken);

        entity.TitleAr = InputGuard.Required(command.TitleAr, "Arabic title");
        entity.TitleEn = InputGuard.Required(command.TitleEn, "English title");
        entity.DescriptionAr = InputGuard.TrimToNull(command.DescriptionAr);
        entity.DescriptionEn = InputGuard.TrimToNull(command.DescriptionEn);
        entity.IsActive = command.IsActive;
        entity.SortOrder = command.SortOrder;

        await db.SaveChangesAsync(cancellationToken);
        return ServiceRequestMapping.MapVacantJob(entity);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await db.VacantJobs.FirstOrDefaultAsync(j => j.Id == id, cancellationToken)
            ?? throw new ApplicationNotFoundException($"Vacant job '{id}' was not found.");
        await accessPolicyEvaluator.RequireAccessAsync(entity, "vacant_jobs", "delete", "resource", cancellationToken);

        var inUse = await db.EmploymentApplicationRequests.AnyAsync(r => r.VacantJobId == id, cancellationToken);
        if (inUse)
            entity.IsActive = false;
        else
            db.VacantJobs.Remove(entity);

        await db.SaveChangesAsync(cancellationToken);
    }
}
