using CRM.Medical.Application.Authorization;
using CRM.Medical.Application.Common.Responses;
using CRM.Medical.Application.Common.Storage;
using CRM.Medical.Application.Exceptions;
using CRM.Medical.Application.Features.ServiceRequests.CQRS;
using CRM.Medical.Application.Features.ServiceRequests.DTOs;
using CRM.Medical.Application.Features.ServiceRequests.Services;
using CRM.Medical.Domain.Entities.ServiceRequests;
using CRM.Medical.Infrastructure.Common;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.ServiceRequests;

public sealed class EmploymentApplicationService(
    MedicalDbContext db,
    IFileStorageService fileStorage,
    IAccessPolicyEvaluator accessPolicyEvaluator) : IEmploymentApplicationService
{
    public async Task<ServiceRequestSubmissionResponseDto> SubmitAsync(SubmitEmploymentApplicationCommand command, CancellationToken cancellationToken)
    {
        if (command.YearsOfExperience < 0)
            throw new ApplicationBadRequestException("Years of experience cannot be negative.");
        ServiceRequestRules.ValidateEmail(command.Email);

        var jobExists = await db.VacantJobs.AnyAsync(j => j.Id == command.VacantJobId && j.IsActive, cancellationToken);
        if (!jobExists)
            throw new ApplicationBadRequestException($"Active vacant job '{command.VacantJobId}' was not found.");

        if (command.CvFile is null)
            throw new ApplicationBadRequestException("CV file is required.");

        var cvUrl = await fileStorage.UploadPdfAsync(command.CvFile, cancellationToken);
        db.EmploymentApplicationRequests.Add(new EmploymentApplicationRequest
        {
            FullName = InputGuard.Required(command.FullName, "Full name"),
            ResidencePlace = InputGuard.Required(command.ResidencePlace, "Residence place"),
            MobileNumber = InputGuard.Required(command.MobileNumber, "Mobile number"),
            Email = command.Email.Trim(),
            AcademicDegree = InputGuard.Required(command.AcademicDegree, "Academic degree"),
            PreviousExperience = InputGuard.Required(command.PreviousExperience, "Previous experience"),
            YearsOfExperience = command.YearsOfExperience,
            Skills = InputGuard.Required(command.Skills, "Skills"),
            AdditionalCertificates = InputGuard.TrimToNull(command.AdditionalCertificates),
            VacantJobId = command.VacantJobId,
            CvFileUrl = cvUrl,
            CvOriginalFileName = command.CvFile.FileName,
            Status = "New"
        });

        await db.SaveChangesAsync(cancellationToken);
        return new ServiceRequestSubmissionResponseDto(ServiceRequestRules.EmploymentSuccessMessage);
    }

    public async Task<PagedResult<EmploymentApplicationRequestDto>> ListAsync(
        int page,
        int pageSize,
        string? status,
        CancellationToken cancellationToken)
    {
        var query = db.EmploymentApplicationRequests.AsNoTracking().Include(r => r.VacantJob).AsQueryable();
        query = await accessPolicyEvaluator.ApplyAsync(query, "employment_application_requests", "read", cancellationToken);
        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(r => r.Status == status.Trim());

        return await query
            .OrderByDescending(r => r.CreatedAt)
            .ToPagedResultAsync(page, pageSize, ServiceRequestMapping.MapEmploymentApplication, cancellationToken);
    }

    public async Task<EmploymentApplicationRequestDto> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var query = await accessPolicyEvaluator.ApplyAsync(
            db.EmploymentApplicationRequests.AsNoTracking().Include(r => r.VacantJob),
            "employment_application_requests",
            "read",
            cancellationToken);
        var entity = await query.FirstOrDefaultAsync(r => r.Id == id, cancellationToken)
            ?? throw new ApplicationNotFoundException($"Employment application '{id}' was not found.");
        return ServiceRequestMapping.MapEmploymentApplication(entity);
    }

    public async Task<EmploymentApplicationRequestDto> UpdateStatusAsync(
        int id,
        string status,
        string? notes,
        CancellationToken cancellationToken)
    {
        ServiceRequestRules.ValidateStatus(status, ServiceRequestRules.EmploymentStatuses);
        var entity = await db.EmploymentApplicationRequests.Include(r => r.VacantJob)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken)
            ?? throw new ApplicationNotFoundException($"Employment application '{id}' was not found.");
        await accessPolicyEvaluator.RequireAccessAsync(entity, "employment_application_requests", "update", "resource", cancellationToken);

        entity.Status = status.Trim();
        entity.Notes = InputGuard.TrimToNull(notes);
        await db.SaveChangesAsync(cancellationToken);
        return ServiceRequestMapping.MapEmploymentApplication(entity);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await db.EmploymentApplicationRequests.FirstOrDefaultAsync(r => r.Id == id, cancellationToken)
            ?? throw new ApplicationNotFoundException($"Employment application '{id}' was not found.");
        await accessPolicyEvaluator.RequireAccessAsync(entity, "employment_application_requests", "delete", "resource", cancellationToken);

        db.EmploymentApplicationRequests.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
    }
}
