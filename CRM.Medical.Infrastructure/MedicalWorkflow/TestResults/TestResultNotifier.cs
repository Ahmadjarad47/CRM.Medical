using CRM.Medical.Application.Features.Notifications.Services;
using CRM.Medical.Domain.Entities;

namespace CRM.Medical.Infrastructure.MedicalWorkflow;

/// <summary>Announces new results and newly attached PDF reports.</summary>
public sealed class TestResultNotifier(INotificationService notifications, WorkflowPatientResolver patients)
{
    public async Task NotifyCreatedAsync(TestResult result, TestRequest request, CancellationToken cancellationToken)
    {
        var patientId = await patients.ResolveUserIdAsync(request, cancellationToken);
        await SendAsync(
            WorkflowNotificationEventTypes.TestResultCreated,
            WorkflowPatientResolver.Recipients(patientId, request.DoctorId),
            result,
            cancellationToken);
    }

    public async Task NotifyReportReadyAsync(TestResult result, TestRequest request, CancellationToken cancellationToken)
    {
        var patientId = await patients.ResolveUserIdAsync(request, cancellationToken);
        await SendAsync(
            WorkflowNotificationEventTypes.ReportReady,
            WorkflowPatientResolver.Recipients(patientId),
            result,
            cancellationToken);
    }

    private Task SendAsync(
        string eventType,
        IReadOnlyCollection<string> recipients,
        TestResult result,
        CancellationToken cancellationToken)
    {
        var data = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["testResultId"] = result.Id.ToString(),
            ["testRequestId"] = result.TestRequestId.ToString(),
            ["status"] = result.Status
        };
        if (!string.IsNullOrWhiteSpace(result.PdfUrl))
            data["reportUrl"] = result.PdfUrl;

        return notifications.SendWorkflowNotificationAsync(
            new WorkflowNotificationRequest(eventType, recipients, data), cancellationToken);
    }
}
