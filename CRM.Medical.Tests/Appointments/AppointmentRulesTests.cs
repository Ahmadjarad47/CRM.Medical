using CRM.Medical.Domain.Entities;
using CRM.Medical.Infrastructure.MedicalWorkflow;

namespace CRM.Medical.Tests.Appointments;

public sealed class AppointmentRulesTests
{
    // 2026-06-15 is a Monday.
    private static readonly DateTime Monday = new(2026, 6, 15, 0, 0, 0, DateTimeKind.Utc);

    private static Appointment Booking() => new()
    {
        AvailabilityId = 1,
        ProviderUserId = "doctor-1",
        StartTime = Monday.AddHours(10),
        EndTime = Monday.AddHours(10.5)
    };

    [Fact]
    public void Editing_with_the_same_availability_keeps_the_booked_time()
    {
        var availability = Window(1, "doctor-1", DayOfWeek.Monday);

        var (start, end) = AppointmentRules.ResolveUpdatedWindow(Booking(), availability);

        Assert.Equal(Monday.AddHours(10), start);
        Assert.Equal(Monday.AddHours(10.5), end);
    }

    [Fact]
    public void Choosing_another_availability_moves_the_booking()
    {
        var availability = Window(2, "doctor-1", DayOfWeek.Wednesday);

        var (start, _) = AppointmentRules.ResolveUpdatedWindow(Booking(), availability);

        Assert.Equal(Monday.AddDays(2).AddHours(9), start);
    }

    [Fact]
    public void A_booking_only_blocks_its_own_provider()
    {
        Availability[] windows = [Window(1, "doctor-1", DayOfWeek.Monday), Window(2, "doctor-2", DayOfWeek.Monday)];

        var slots = AppointmentSlotCalculator.BuildSlots(Monday, windows, [Booking()]);

        Assert.Equal(8, slots.Count);
        var booked = Assert.Single(slots, slot => !slot.IsAvailable);
        Assert.Equal(1, booked.AvailabilityId);
        Assert.Equal(Monday.AddHours(10), booked.StartTime);
    }

    private static Availability Window(int id, string providerId, DayOfWeek day) => new()
    {
        Id = id,
        UserId = providerId,
        DayOfWeek = day,
        StartTime = TimeSpan.FromHours(9),
        EndTime = TimeSpan.FromHours(11),
        SlotDuration = 30,
        IsActive = true
    };
}
