using CRM.Medical.Application.Features.Appointments.DTOs;
using CRM.Medical.Domain.Entities;

namespace CRM.Medical.Infrastructure.MedicalWorkflow;

/// <summary>Cuts availability windows into slots and marks the ones already booked.</summary>
internal static class AppointmentSlotCalculator
{
    public static IReadOnlyList<AppointmentAvailabilitySlotDto> BuildSlots(
        DateTime dayStart,
        IEnumerable<Availability> windows,
        IReadOnlyCollection<Appointment> appointments)
    {
        var slots = new List<AppointmentAvailabilitySlotDto>();
        foreach (var window in windows)
        {
            var slotDuration = TimeSpan.FromMinutes(window.SlotDuration);
            var windowEnd = dayStart.Add(window.EndTime);

            for (var start = dayStart.Add(window.StartTime); start + slotDuration <= windowEnd; start += slotDuration)
            {
                var end = start + slotDuration;

                // A booking only blocks the slots of its own provider.
                var booking = appointments.FirstOrDefault(x =>
                    x.ProviderUserId == window.UserId &&
                    start < x.EndTime &&
                    end > x.StartTime);

                slots.Add(new AppointmentAvailabilitySlotDto(
                    window.Id,
                    start,
                    end,
                    window.SlotDuration,
                    booking is null,
                    booking?.Id,
                    booking?.TestRequestId));
            }
        }

        return slots;
    }
}
