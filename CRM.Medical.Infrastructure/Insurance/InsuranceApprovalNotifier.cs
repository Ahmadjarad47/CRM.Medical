using CRM.Medical.Application.Features.Notifications.Services;
using CRM.Medical.Domain.Entities.Insurance;
using Microsoft.Extensions.Logging;

namespace CRM.Medical.Infrastructure.Insurance;

/// <summary>Tells the patient about a status change; a failed notification never fails the request.</summary>
public sealed class InsuranceApprovalNotifier(
    INotificationService notifications,
    ILogger<InsuranceApprovalNotifier> logger)
{
    public async Task NotifyStatusChangedAsync(
        InsuranceApprovalRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            await notifications.SendToUserAsync(
                request.PatientId,
                "Insurance approval request updated",
                $"Your insurance approval request status is now {request.Status}.",
                new Dictionary<string, string>
                {
                    ["type"] = "insurance_approval_request",
                    ["requestId"] = request.Id.ToString(),
                    ["status"] = request.Status.ToString()
                },
                cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to notify patient {PatientId} about insurance approval request {RequestId}.", request.PatientId, request.Id);
        }
    }
}
