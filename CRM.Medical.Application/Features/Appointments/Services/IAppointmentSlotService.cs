using CRM.Medical.Application.Features.Appointments.DTOs;

namespace CRM.Medical.Application.Features.Appointments.Services;

public interface IAppointmentSlotService
{
    Task<AppointmentDayAvailabilityDto> GetDayAvailabilityAsync(
        DateTime date,
        string? userId,
        CancellationToken cancellationToken);
}
