using System.Net.Mail;
using CRM.Medical.Application.Exceptions;

namespace CRM.Medical.Infrastructure.ServiceRequests;

/// <summary>Messages, statuses and checks shared by the public request forms.</summary>
internal static class ServiceRequestRules
{
    public const string EmploymentSuccessMessage = "تم استلام طلبك بنجاح. شكراً لك.";
    public const string MutawaliSuccessMessage = "تم استلام طلبك بنجاح. نشكر ثقتك بمخبر المتوالي.";

    public static readonly HashSet<string> EmploymentStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "New", "UnderReview", "Accepted", "Rejected"
    };

    public static readonly HashSet<string> RequestStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "New", "UnderReview", "Approved", "Rejected"
    };

    public static void ValidateEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ApplicationBadRequestException("Email is required.");
        try
        {
            _ = new MailAddress(email);
        }
        catch (FormatException)
        {
            throw new ApplicationBadRequestException("Email is invalid.");
        }
    }

    public static void ValidateStatus(string status, HashSet<string> allowed)
    {
        if (string.IsNullOrWhiteSpace(status) || !allowed.Contains(status.Trim()))
            throw new ApplicationBadRequestException("Status is invalid.");
    }
}
