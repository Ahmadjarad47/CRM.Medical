using CRM.Medical.Application.Common.Time;
using CRM.Medical.Application.Features.Dashboard.Queries.GetDashboard;
using CRM.Medical.Domain.Entities;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.Dashboard;

public sealed class DashboardChartBuilder(MedicalDbContext dbContext, IDateTimeProvider dateTimeProvider)
{
    public async Task<int> CountUsersInRole(string roleName, CancellationToken cancellationToken)
    {
        return await
            (from userRole in dbContext.Set<IdentityUserRole<string>>().AsNoTracking()
             join role in dbContext.Roles.AsNoTracking() on userRole.RoleId equals role.Id
             where role.Name == roleName
             select userRole.UserId)
            .Distinct()
            .CountAsync(cancellationToken);
    }

    public async Task<List<DashboardTimeSeriesItem>> BuildMonthlyRequestChart(
        IQueryable<TestRequest> scopedTestRequests,
        CancellationToken cancellationToken)
    {
        var startMonth = GetUtcMonthStart(dateTimeProvider.UtcNow).AddMonths(-5);

        var rows = await scopedTestRequests
            .Where(x => x.RequestDate >= startMonth)
            .GroupBy(x => new { x.RequestDate.Year, x.RequestDate.Month })
            .Select(x => new { x.Key.Year, x.Key.Month, Count = x.Count() })
            .ToListAsync(cancellationToken);

        return BuildMonthSeries(startMonth, rows.Select(x => (x.Year, x.Month, (double)x.Count)));
    }

    public async Task<List<DashboardTimeSeriesItem>> BuildMonthlyRevenueChart(
        IQueryable<TestRequest> scopedTestRequests,
        CancellationToken cancellationToken)
    {
        var startMonth = GetUtcMonthStart(dateTimeProvider.UtcNow).AddMonths(-5);

        var rows = await scopedTestRequests
            .Where(x => x.RequestDate >= startMonth)
            .GroupBy(x => new { x.RequestDate.Year, x.RequestDate.Month })
            .Select(x => new { x.Key.Year, x.Key.Month, Revenue = x.Sum(y => y.TotalAmount) })
            .ToListAsync(cancellationToken);

        return BuildMonthSeries(startMonth, rows.Select(x => (x.Year, x.Month, x.Revenue)));
    }

    public static async Task<List<DashboardChartItem>> BuildCountChart(
        IQueryable<string?> source,
        string fallbackLabel,
        CancellationToken cancellationToken)
    {
        var rows = await source
            .Select(value => value == null || value == string.Empty ? fallbackLabel : value)
            .GroupBy(value => value)
            .Select(group => new { Label = group.Key, Count = group.Count() })
            .OrderByDescending(group => group.Count)
            .ToListAsync(cancellationToken);

        return rows
            .Select(row => new DashboardChartItem(row.Label!, row.Count, 0d))
            .ToList();
    }

    private static List<DashboardTimeSeriesItem> BuildMonthSeries(
        DateTime startMonth,
        IEnumerable<(int Year, int Month, double Value)> rows)
    {
        var values = rows.ToDictionary(x => $"{x.Year:D4}-{x.Month:D2}", x => x.Value);
        var series = new List<DashboardTimeSeriesItem>(6);

        for (var i = 0; i < 6; i++)
        {
            var month = startMonth.AddMonths(i);
            var key = $"{month.Year:D4}-{month.Month:D2}";
            series.Add(new DashboardTimeSeriesItem(
                key,
                month.ToString("MMM yyyy"),
                values.GetValueOrDefault(key)));
        }

        return series;
    }

    private static DateTime GetUtcMonthStart(DateTime utcDateTime) =>
        new(utcDateTime.Year, utcDateTime.Month, 1, 0, 0, 0, DateTimeKind.Utc);
}
