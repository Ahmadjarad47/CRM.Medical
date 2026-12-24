using CRM.Medical.Application.Features.Dashboard.Queries.GetDashboard;
using CRM.Medical.Application.Features.Users.Constants;
using CRM.Medical.Domain.Entities;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.Dashboard;

/// <summary>Builds the dashboard for one role: every number only counts rows that role may see.</summary>
public sealed class DashboardReadService(MedicalDbContext dbContext, DashboardChartBuilder charts)
    : IDashboardReadService
{
    public async Task<DashboardResponse> GetDashboardAsync(string role, string userId, CancellationToken cancellationToken)
    {
        var scope = new DashboardScopedQueries(dbContext, role, userId);
        var testRequests = scope.TestRequests();
        var testResults = scope.TestResults();
        var complaints = scope.Complaints();
        var medicalTests = scope.MedicalTests(testRequests);

        var summary = await BuildSummaryAsync(
            scope, testRequests, testResults, complaints, medicalTests, cancellationToken);
        var chartData = new DashboardCharts(
            RequestStatus: await DashboardChartBuilder.BuildCountChart(
                testRequests.Select(x => x.Status), "Unknown", cancellationToken),
            ResultStatus: await DashboardChartBuilder.BuildCountChart(
                testResults.Select(x => x.Status), "Unknown", cancellationToken),
            TestCategoryBreakdown: await DashboardChartBuilder.BuildCountChart(
                medicalTests.Select(x => x.CategoryMedical.NameEn), "Uncategorized", cancellationToken),
            MonthlyRequests: await charts.BuildMonthlyRequestChart(testRequests, cancellationToken),
            MonthlyRevenue: await charts.BuildMonthlyRevenueChart(testRequests, cancellationToken),
            UserRoleDistribution: BuildRoleDistribution(scope.IsAdmin, summary, scope.IsAdmin
                ? await charts.CountUsersInRole(UserRoles.Admin, cancellationToken)
                : 0));
        var workflow = await DashboardWorkflowBuilder.BuildWorkflowAsync(testRequests, cancellationToken);

        var recent = new DashboardRecentData(
            TestRequests: await testRequests
                .OrderByDescending(x => x.RequestDate)
                .ThenByDescending(x => x.Id)
                .Select(x => new RecentTestRequestItem(
                    x.Id,
                    x.RequestDate,
                    x.Status,
                    x.TotalAmount,
                    x.MedicalTest.NameEn,
                    x.DoctorId,
                    x.LabClientId,
                    x.DirectPatientId,
                    x.ExternalPatient != null ? x.ExternalPatient.FullName : null))
                .Take(10)
                .ToListAsync(cancellationToken),
            TestResults: await testResults
                .OrderByDescending(x => x.ResultDate)
                .ThenByDescending(x => x.Id)
                .Select(x => new RecentTestResultItem(
                    x.Id,
                    x.TestRequestId,
                    x.ResultDate,
                    x.Status,
                    x.PdfUrl,
                    x.TestRequest.MedicalTest.NameEn))
                .Take(10)
                .ToListAsync(cancellationToken),
            Complaints: await complaints
                .OrderByDescending(x => x.CreatedAt)
                .ThenByDescending(x => x.Id)
                .Select(x => new RecentComplaintItem(
                    x.Id,
                    x.Title,
                    x.Status,
                    x.UserId,
                    x.CreatedAt))
                .Take(10)
                .ToListAsync(cancellationToken));

        return new DashboardResponse(
            new DashboardScope(
                Role: role,
                UserId: userId,
                IsGlobalDashboard: scope.IsAdmin,
                AppliedFilters: scope.AppliedFilters()),
            summary,
            workflow,
            chartData,
            recent);
    }

    private async Task<DashboardSummary> BuildSummaryAsync(
        DashboardScopedQueries scope,
        IQueryable<TestRequest> testRequests,
        IQueryable<TestResult> testResults,
        IQueryable<Complaint> complaints,
        IQueryable<MedicalTest> medicalTests,
        CancellationToken cancellationToken)
    {
        // Admins count accounts; everyone else counts the people on their own requests.
        Task<int> CountPeopleAsync(string roleName, IQueryable<string?> onRequests) => scope.IsAdmin
            ? charts.CountUsersInRole(roleName, cancellationToken)
            : onRequests.Where(id => id != null).Distinct().CountAsync(cancellationToken);

        var doctors = await CountPeopleAsync(UserRoles.Doctor, testRequests.Select(x => x.DoctorId));
        var patients = await CountPeopleAsync(UserRoles.Patient, testRequests.Select(x => x.DirectPatientId));
        var labPartners = await CountPeopleAsync(UserRoles.LabPartner, testRequests.Select(x => x.LabClientId));

        return new DashboardSummary(
            TotalUsers: scope.IsAdmin
                ? await dbContext.Users.AsNoTracking().CountAsync(cancellationToken)
                : patients + doctors + labPartners,
            TotalDoctors: doctors,
            TotalPatients: patients,
            TotalLabPartners: labPartners,
            TotalMedicalTests: await medicalTests.CountAsync(cancellationToken),
            TotalTestRequests: await testRequests.CountAsync(cancellationToken),
            TotalResults: await testResults.CountAsync(cancellationToken),
            CompletedResults: await testResults.CountAsync(x => x.Status == "Completed", cancellationToken),
            TotalExternalPatients: await scope.ExternalPatients().CountAsync(cancellationToken),
            TotalComplaints: await complaints.CountAsync(cancellationToken),
            TotalTemplates: await scope.Templates().CountAsync(cancellationToken),
            TotalRevenue: await testRequests.SumAsync(x => (double?)x.TotalAmount, cancellationToken) ?? 0d);
    }

    private static List<DashboardChartItem> BuildRoleDistribution(bool isAdmin, DashboardSummary summary, int admins)
    {
        List<DashboardChartItem> items =
        [
            new(UserRoles.Doctor, summary.TotalDoctors, 0d),
            new(UserRoles.Patient, summary.TotalPatients, 0d),
            new(UserRoles.LabPartner, summary.TotalLabPartners, 0d)
        ];
        if (isAdmin)
            items.Insert(0, new DashboardChartItem(UserRoles.Admin, admins, 0d));
        return items;
    }
}
