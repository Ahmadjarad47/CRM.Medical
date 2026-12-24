using CRM.Medical.Application.Exceptions;
using CRM.Medical.Application.Features.Users.Constants;
using CRM.Medical.Domain.Constants;
using CRM.Medical.Domain.Entities;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.MedicalWorkflow;

/// <summary>Booking checks that need the database: availability, provider, test request and overlaps.</summary>
public sealed class AppointmentBookingValidator(MedicalDbContext db, UserManager<User> userManager)
{
    public async Task<Availability> GetAvailabilityAsync(
        int availabilityId,
        CancellationToken cancellationToken)
    {
        var availability = await db.Availabilities
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == availabilityId, cancellationToken)
            ?? throw new ApplicationNotFoundException($"Availability '{availabilityId}' was not found.");

        if (!availability.IsActive)
            throw new ApplicationBadRequestException("The selected availability is inactive.");

        return availability;
    }

    public async Task EnsureNoAppointmentOverlapAsync(
        string providerUserId,
        DateTime startTimeUtc,
        DateTime endTimeUtc,
        int? excludeAppointmentId,
        CancellationToken cancellationToken)
    {
        var hasOverlap = await db.Appointments
            .AsNoTracking()
            .AnyAsync(
                x => x.ProviderUserId == providerUserId &&
                     x.Id != (excludeAppointmentId ?? 0) &&
                     x.Status != AppointmentStatuses.Cancelled &&
                     startTimeUtc < x.EndTime &&
                     endTimeUtc > x.StartTime,
                cancellationToken);

        if (hasOverlap)
            throw new ApplicationConflictException("Provider already has an appointment in this time range.");
    }

    public async Task<TestRequest> GetBookableTestRequestAsync(int testRequestId, CancellationToken cancellationToken)
    {
        var testRequest = await db.TestRequests
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == testRequestId, cancellationToken)
            ?? throw new ApplicationNotFoundException($"Test request '{testRequestId}' was not found.");

        EnsureRequestCanBeBooked(testRequest);
        return testRequest;
    }

    public async Task EnsureProviderExistsAsync(string providerUserId) => _ = await FindProviderAsync(providerUserId);

    public async Task EnsureProviderMatchesTestRequestAsync(TestRequest testRequest, string providerUserId)
    {
        var provider = await FindProviderAsync(providerUserId);
        var matchesDoctor = testRequest.DoctorId == providerUserId
            && await userManager.IsInRoleAsync(provider, UserRoles.Doctor);
        if (matchesDoctor)
            return;

        var matchesLabPartner = testRequest.LabClientId == providerUserId
            && await userManager.IsInRoleAsync(provider, UserRoles.LabPartner);
        if (!matchesLabPartner)
            throw new ApplicationBadRequestException("The selected provider is not assigned to this test request.");
    }

    private async Task<User> FindProviderAsync(string providerUserId) =>
        await userManager.FindByIdAsync(providerUserId)
        ?? throw new ApplicationBadRequestException("Assigned provider was not found.");

    private static void EnsureRequestCanBeBooked(TestRequest testRequest)
    {
        if (string.Equals(testRequest.Status, TestRequestStatuses.Cancelled, StringComparison.OrdinalIgnoreCase))
            throw new ApplicationBadRequestException("Cannot create appointments for cancelled test requests.");

        if (string.Equals(testRequest.Status, TestRequestStatuses.Completed, StringComparison.OrdinalIgnoreCase))
            throw new ApplicationBadRequestException("Cannot create appointments for completed test requests.");
    }
}
