using CRM.Medical.Application.Exceptions;

namespace CRM.Medical.Infrastructure.MedicalWorkflow;

internal static class AvailabilityRules
{
    public static void Validate(
        DayOfWeek dayOfWeek,
        TimeSpan startTime,
        TimeSpan endTime,
        int slotDuration)
    {
        if (!Enum.IsDefined(dayOfWeek))
            throw new ApplicationBadRequestException("DayOfWeek is invalid.");

        if (startTime >= endTime)
            throw new ApplicationBadRequestException("StartTime must be before EndTime.");

        if (slotDuration <= 0)
            throw new ApplicationBadRequestException("SlotDuration must be greater than zero.");

        var duration = endTime - startTime;
        var slotTicks = TimeSpan.FromMinutes(slotDuration).Ticks;
        if (duration.Ticks % slotTicks != 0)
            throw new ApplicationBadRequestException("Availability window length must be a multiple of SlotDuration.");
    }
}
