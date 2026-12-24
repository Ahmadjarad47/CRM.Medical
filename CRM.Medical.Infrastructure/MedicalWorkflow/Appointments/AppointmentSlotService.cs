using CRM.Medical.Application.Abstractions;
using CRM.Medical.Application.Exceptions;
using CRM.Medical.Application.Features.Appointments.DTOs;
using CRM.Medical.Application.Features.Appointments.Services;
using CRM.Medical.Application.Features.Users.Constants;
using CRM.Medical.Domain.Constants;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.MedicalWorkflow;

/// <summary>Splits a provider's availability windows for one day into free and booked slots.</summary>
public sealed class AppointmentSlotService(
    MedicalDbContext db,
    ICurrentUserAccessor currentUser,
    AppointmentAccess access,
    AppointmentBookingValidator bookingValidator) : IAppointmentSlotService
{
    public async Task<AppointmentDayAvailabilityDto> GetDayAvailabilityAsync(
        DateTime date,
        string? userId,
        CancellationToken cancellationToken)
    {
        access.EnsureAllowedSchedulingRole();

        if (date == default)
            throw new ApplicationBadRequestException("Date is required.");

        var providerUserId = access.ResolveProviderUserIdForRead(userId);
        await bookingValidator.EnsureProviderExistsAsync(providerUserId);

        // Patients book with any provider, so they see every active window of the day.
        var allProviders = currentUser.IsInRole(UserRoles.Patient);

        var dayStart = NormalizeToUtcDayStart(date);
        var dayEnd = dayStart.AddDays(1);
        var dayOfWeek = dayStart.DayOfWeek;

        var windows = await db.Availabilities
            .AsNoTracking()
            .Where(x =>
                (allProviders || x.UserId == providerUserId) &&
                x.DayOfWeek == dayOfWeek &&
                x.IsActive)
            .OrderBy(x => x.StartTime)
            .ToListAsync(cancellationToken);

        var appointments = await db.Appointments
            .AsNoTracking()
            .Where(x =>
                (allProviders || x.ProviderUserId == providerUserId) &&
                x.Status != AppointmentStatuses.Cancelled &&
                x.StartTime < dayEnd &&
                x.EndTime > dayStart)
            .OrderBy(x => x.StartTime)
            .ToListAsync(cancellationToken);

        var windowDtos = windows
            .Select(window => new AppointmentAvailabilityWindowDto(
                window.Id,
                dayStart.Add(window.StartTime),
                dayStart.Add(window.EndTime),
                window.SlotDuration))
            .ToList();

        var slots = AppointmentSlotCalculator.BuildSlots(dayStart, windows, appointments);
        var availableSlots = slots.Count(x => x.IsAvailable);

        return new AppointmentDayAvailabilityDto(
            providerUserId,
            dayStart,
            windowDtos,
            slots,
            slots.Count,
            availableSlots,
            slots.Count - availableSlots);
    }

    private static DateTime NormalizeToUtcDayStart(DateTime value) =>
        value.Kind switch
        {
            DateTimeKind.Utc => value.Date,
            DateTimeKind.Local => value.ToUniversalTime().Date,
            _ => DateTime.SpecifyKind(value.Date, DateTimeKind.Utc)
        };
}
