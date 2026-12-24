using CRM.Medical.Application.Features.Users.Constants;
using CRM.Medical.Domain.Entities;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.Dashboard;

/// <summary>The rows one user may see on the dashboard, by role.</summary>
internal sealed class DashboardScopedQueries(MedicalDbContext dbContext, string role, string userId)
{
    public bool IsAdmin => role == UserRoles.Admin;

    public IQueryable<TestRequest> TestRequests()
    {
        var query = dbContext.TestRequests
            .AsNoTracking()
            .Include(x => x.MedicalTest)
            .Include(x => x.ExternalPatient)
            .AsQueryable();

        return role switch
        {
            UserRoles.Admin => query,
            UserRoles.Doctor => query.Where(x => x.DoctorId == userId),
            UserRoles.LabPartner => query.Where(x => x.LabClientId == userId),
            UserRoles.Patient => query.Where(x =>
                x.DirectPatientId == userId ||
                (x.ExternalPatient != null && x.ExternalPatient.LinkedDirectPatientId == userId)),
            _ => query.Where(_ => false)
        };
    }

    public IQueryable<TestResult> TestResults()
    {
        var query = dbContext.TestResults
            .AsNoTracking()
            .Include(x => x.TestRequest)
                .ThenInclude(x => x.MedicalTest)
            .Include(x => x.TestRequest)
                .ThenInclude(x => x.ExternalPatient)
            .AsQueryable();

        return role switch
        {
            UserRoles.Admin => query,
            UserRoles.Doctor => query.Where(x => x.TestRequest.DoctorId == userId),
            UserRoles.LabPartner => query.Where(x => x.TestRequest.LabClientId == userId),
            UserRoles.Patient => query.Where(x =>
                x.TestRequest.DirectPatientId == userId ||
                (x.TestRequest.ExternalPatient != null && x.TestRequest.ExternalPatient.LinkedDirectPatientId == userId)),
            _ => query.Where(_ => false)
        };
    }

    public IQueryable<ExternalPatient> ExternalPatients()
    {
        var query = dbContext.ExternalPatients.AsNoTracking().AsQueryable();

        return role switch
        {
            UserRoles.Admin => query,
            UserRoles.Doctor => query.Where(x => x.TestRequests.Any(r => r.DoctorId == userId)),
            UserRoles.LabPartner => query.Where(x => x.TestRequests.Any(r => r.LabClientId == userId)),
            UserRoles.Patient => query.Where(x => x.LinkedDirectPatientId == userId),
            _ => query.Where(_ => false)
        };
    }

    public IQueryable<Complaint> Complaints()
    {
        var query = dbContext.Complaints.AsNoTracking().AsQueryable();
        return IsAdmin ? query : query.Where(x => x.UserId == userId);
    }

    public IQueryable<Template> Templates()
    {
        var query = dbContext.Templates.AsNoTracking().AsQueryable();
        return IsAdmin
            ? query
            : query.Where(x => x.Role == role || x.CreatedByUserId == userId);
    }

    public IQueryable<MedicalTest> MedicalTests(IQueryable<TestRequest> scopedTestRequests)
    {
        var query = dbContext.MedicalTests.AsNoTracking().Include(x => x.CategoryMedical).AsQueryable();
        return IsAdmin
            ? query
            : query.Where(x => scopedTestRequests.Select(r => r.MedicalTestId).Contains(x.Id));
    }

    public IReadOnlyDictionary<string, string> AppliedFilters()
    {
        return role switch
        {
            UserRoles.Admin => new Dictionary<string, string> { ["scope"] = "all" },
            UserRoles.Doctor => new Dictionary<string, string>
            {
                ["scope"] = "doctor",
                ["doctorId"] = userId
            },
            UserRoles.LabPartner => new Dictionary<string, string>
            {
                ["scope"] = "labPartner",
                ["labPartnerId"] = userId
            },
            UserRoles.Patient => new Dictionary<string, string>
            {
                ["scope"] = "patient",
                ["patientId"] = userId
            },
            _ => new Dictionary<string, string> { ["scope"] = "unknown" }
        };
    }
}
