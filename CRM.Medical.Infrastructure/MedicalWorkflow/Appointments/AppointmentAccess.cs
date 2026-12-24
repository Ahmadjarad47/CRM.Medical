using CRM.Medical.Application.Abstractions;
using CRM.Medical.Application.Exceptions;
using CRM.Medical.Application.Features.MedicalWorkflow;
using CRM.Medical.Application.Features.Users.Constants;
using CRM.Medical.Domain.Entities;

namespace CRM.Medical.Infrastructure.MedicalWorkflow;

/// <summary>Who may schedule, and which appointments and providers the current user may touch.</summary>
public sealed class AppointmentAccess(ICurrentUserAccessor currentUser)
{
    public void EnsureAllowedSchedulingRole()
    {
        MedicalWorkflowAuthorization.RequireAuthenticatedUser(currentUser);
        if (IsAdmin() || currentUser.IsInRole(UserRoles.Doctor) || currentUser.IsInRole(UserRoles.LabPartner) || currentUser.IsInRole(UserRoles.Patient))
            return;

        throw new ApplicationForbiddenException("Only Admin, Doctor, LabPartner, or Patient can manage appointments.");
    }

    public void EnsureCanAccessAppointment(Appointment appointment)
    {
        var actorId = currentUser.GetRequiredUserId();
        if (!IsAdmin() &&
            !string.Equals(appointment.ProviderUserId, actorId, StringComparison.Ordinal) &&
            !string.Equals(appointment.CreatedByUserId, actorId, StringComparison.Ordinal))
            throw new ApplicationForbiddenException("You cannot access this appointment.");
    }

    public string ResolveProviderUserIdFromAvailability(string? userId, Availability availability)
    {
        var actorId = currentUser.GetRequiredUserId();
        var providerUserId = availability.UserId;

        if (!string.IsNullOrWhiteSpace(userId) &&
            !string.Equals(userId.Trim(), providerUserId, StringComparison.Ordinal))
            throw new ApplicationBadRequestException("UserId must match the owner of the selected availability.");

        if (!IsAdmin() && !string.Equals(providerUserId, actorId, StringComparison.Ordinal))
            throw new ApplicationForbiddenException("You can only create or update appointments for your own account.");

        return providerUserId;
    }

    public string ResolveProviderUserIdForRead(string? userId)
    {
        var actorId = currentUser.GetRequiredUserId();

        if (string.IsNullOrWhiteSpace(userId))
            return actorId;

        var providerUserId = userId.Trim();
        if (!IsAdmin() && !string.Equals(providerUserId, actorId, StringComparison.Ordinal))
            throw new ApplicationForbiddenException("You can only read your own availability.");

        return providerUserId;
    }

    public bool IsAdmin() => currentUser.IsInRole(UserRoles.Admin);
}
