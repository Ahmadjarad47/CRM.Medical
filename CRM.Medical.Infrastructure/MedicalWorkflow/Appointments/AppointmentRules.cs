using CRM.Medical.Application.Exceptions;
using CRM.Medical.Domain.Constants;
using CRM.Medical.Domain.Entities;

namespace CRM.Medical.Infrastructure.MedicalWorkflow;

/// <summary>Pure appointment rules: times, availability windows and patient location.</summary>
internal static class AppointmentRules
{
    public static void ValidateTimeRange(DateTime startTimeUtc, DateTime endTimeUtc)
    {
        if (startTimeUtc >= endTimeUtc)
            throw new ApplicationBadRequestException("StartTime must be before EndTime.");

        if (startTimeUtc.Date != endTimeUtc.Date)
            throw new ApplicationBadRequestException("Appointment must start and end on the same day.");
    }

    public static void ValidateRequestedWindowMatchesAvailability(
        Availability availability,
        DateTime startTimeUtc,
        DateTime endTimeUtc)
    {
        if (startTimeUtc.DayOfWeek != availability.DayOfWeek)
            throw new ApplicationBadRequestException("StartTime must match the selected availability day.");

        var requestedStart = startTimeUtc.TimeOfDay;
        var requestedEnd = endTimeUtc.TimeOfDay;
        if (requestedStart < availability.StartTime || requestedEnd > availability.EndTime)
            throw new ApplicationBadRequestException("StartTime/EndTime must be within the selected availability window.");
    }

    /// <summary>Editing notes or location must not move the booking; only choosing another availability does.</summary>
    public static (DateTime StartTimeUtc, DateTime EndTimeUtc) ResolveUpdatedWindow(
        Appointment appointment,
        Availability availability) =>
        availability.Id == appointment.AvailabilityId
            ? (appointment.StartTime, appointment.EndTime)
            : ResolveAppointmentWindowFromAvailability(availability, appointment.StartTime);

    private static (DateTime StartTimeUtc, DateTime EndTimeUtc) ResolveAppointmentWindowFromAvailability(
        Availability availability,
        DateTime referenceUtc)
    {
        var referenceDate = referenceUtc.Date;
        var daysUntil = ((int)availability.DayOfWeek - (int)referenceDate.DayOfWeek + 7) % 7;
        var targetDate = referenceDate.AddDays(daysUntil);

        var startTimeUtc = targetDate.Add(availability.StartTime);
        var endTimeUtc = targetDate.Add(availability.EndTime);

        if (daysUntil == 0 && startTimeUtc < referenceUtc)
        {
            targetDate = targetDate.AddDays(7);
            startTimeUtc = targetDate.Add(availability.StartTime);
            endTimeUtc = targetDate.Add(availability.EndTime);
        }

        return (startTimeUtc, endTimeUtc);
    }

    public static void ValidatePatientLocation(
        string patientLocationType,
        double? patientLatitude,
        double? patientLongitude)
    {
        var normalizedType = NormalizePatientLocationType(patientLocationType);

        if (patientLatitude is < -90 or > 90)
            throw new ApplicationBadRequestException("PatientLatitude must be in range [-90, 90].");

        if (patientLongitude is < -180 or > 180)
            throw new ApplicationBadRequestException("PatientLongitude must be in range [-180, 180].");

        if (normalizedType is AppointmentPatientLocationTypes.Home or AppointmentPatientLocationTypes.Work)
        {
            if (!patientLatitude.HasValue || !patientLongitude.HasValue)
                throw new ApplicationBadRequestException("PatientLatitude and PatientLongitude are required for Home and Work appointments.");
        }
    }

    public static string NormalizePatientLocationType(string locationType)
    {
        if (string.IsNullOrWhiteSpace(locationType))
            throw new ApplicationBadRequestException("PatientLocationType is required.");

        var normalized = locationType.Trim();
        if (AppointmentPatientLocationTypes.All.Any(x => string.Equals(x, normalized, StringComparison.OrdinalIgnoreCase)))
            return AppointmentPatientLocationTypes.All.First(x => string.Equals(x, normalized, StringComparison.OrdinalIgnoreCase));

        throw new ApplicationBadRequestException("PatientLocationType must be Home, Work, or ComeToUs.");
    }
}
