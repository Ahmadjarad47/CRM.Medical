using CRM.Medical.Application.Features.Notifications.Services;
using CRM.Medical.Domain.Entities;

namespace CRM.Medical.Infrastructure.MedicalWorkflow;

/// <summary>Decides who hears about a new or changed test request and sends the notification.</summary>
public sealed class TestRequestNotifier(
    INotificationService notifications,
    WorkflowPatientResolver patients)
{
    public async Task NotifyCreatedAsync(TestRequest request, CancellationToken cancellationToken)
    {
        var patientId = await patients.ResolveUserIdAsync(request, cancellationToken);
        await SendAsync(
            WorkflowNotificationEventTypes.TestRequestCreated,
            WorkflowPatientResolver.Recipients(patientId, request.DoctorId),
            request,
            cancellationToken);
    }

    public async Task NotifyStatusChangedAsync(TestRequest request, CancellationToken cancellationToken)
    {
        if (MapStatusToEventType(request.Status) is not { } eventType)
            return;

        var patientId = await patients.ResolveUserIdAsync(request, cancellationToken);
        var recipients = eventType switch
        {
            WorkflowNotificationEventTypes.TestRequestApproved or
            WorkflowNotificationEventTypes.TestRequestRejected =>
                WorkflowPatientResolver.Recipients(patientId, request.CreatedByUserId),
            WorkflowNotificationEventTypes.TestRequestSampleReceived or
            WorkflowNotificationEventTypes.TestRequestCompleted =>
                WorkflowPatientResolver.Recipients(patientId, request.DoctorId),
            _ => WorkflowPatientResolver.Recipients(patientId)
        };

        await SendAsync(eventType, recipients, request, cancellationToken);
    }

    private Task SendAsync(
        string eventType,
        IReadOnlyCollection<string> recipients,
        TestRequest request,
        CancellationToken cancellationToken) =>
        notifications.SendWorkflowNotificationAsync(
            new WorkflowNotificationRequest(
                eventType,
                recipients,
                new Dictionary<string, string>(StringComparer.Ordinal)
                {
                    ["testRequestId"] = request.Id.ToString(),
                    ["status"] = request.Status
                }),
            cancellationToken);

    private static string? MapStatusToEventType(string status) => status.Trim() switch
    {
        "Approved" => WorkflowNotificationEventTypes.TestRequestApproved,
        "Rejected" => WorkflowNotificationEventTypes.TestRequestRejected,
        "SampleReceived" => WorkflowNotificationEventTypes.TestRequestSampleReceived,
        "InProgress" => WorkflowNotificationEventTypes.TestRequestInProgress,
        "Completed" => WorkflowNotificationEventTypes.TestRequestCompleted,
        _ => null
    };
}
