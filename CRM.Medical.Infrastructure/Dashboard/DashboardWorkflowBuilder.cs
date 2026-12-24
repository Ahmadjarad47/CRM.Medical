using CRM.Medical.Application.Features.Dashboard.Queries.GetDashboard;
using CRM.Medical.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.Dashboard;

/// <summary>The four lab stages shown at the top of the dashboard.</summary>
internal static class DashboardWorkflowBuilder
{
    public static async Task<DashboardWorkflow> BuildWorkflowAsync(
        IQueryable<TestRequest> scopedTestRequests,
        CancellationToken cancellationToken)
    {
        var statuses = await scopedTestRequests
            .Select(x => x.Status)
            .ToListAsync(cancellationToken);

        var newOrders = statuses.Count(status => MatchesAny(status, "new", "created", "pending", "requested"));
        var receivedSamples = statuses.Count(status => MatchesAny(status, "received", "sample", "collected", "registered"));
        var insideLab = statuses.Count(status => MatchesAny(status, "processing", "in progress", "inside lab", "analy", "running"));
        var readyToIssue = statuses.Count(status => MatchesAny(status, "completed", "ready", "verified", "approved", "issued", "done"));

        return new DashboardWorkflow(
            Title: "مسار طلبات المختبر",
            LiveStatusLabel: "مراقبة مباشرة",
            Stages:
            [
                new DashboardWorkflowStageItem(
                    Key: "new-orders",
                    Title: "طلب جديد",
                    Subtitle: "مسجل في البوابة",
                    Count: newOrders,
                    Badge: "2%+",
                    Icon: "monitor",
                    Accent: "cyan",
                    SortOrder: 1),
                new DashboardWorkflowStageItem(
                    Key: "received-samples",
                    Title: "استلام العينة",
                    Subtitle: "التسجيل وفحص الجودة",
                    Count: receivedSamples,
                    Badge: "في الانتظار",
                    Icon: "droplet",
                    Accent: "sky",
                    SortOrder: 2),
                new DashboardWorkflowStageItem(
                    Key: "inside-lab",
                    Title: "داخل المختبر",
                    Subtitle: "التحليل وتشغيل الأجهزة",
                    Count: insideLab,
                    Badge: "قيد التنفيذ",
                    Icon: "loader",
                    Accent: "amber",
                    SortOrder: 3),
                new DashboardWorkflowStageItem(
                    Key: "ready-to-issue",
                    Title: "جاهز للإصدار",
                    Subtitle: "مراجعة الأخصائي والاعتماد",
                    Count: readyToIssue,
                    Badge: "موثق",
                    Icon: "check-circle",
                    Accent: "violet",
                    SortOrder: 4)
            ]);
    }

    private static bool MatchesAny(string? value, params string[] tokens)
    {
        if (string.IsNullOrWhiteSpace(value))
            return false;

        foreach (var token in tokens)
        {
            if (value.Contains(token, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }
}
