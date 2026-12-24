using CRM.Medical.Application.Features.Appointments.CQRS;
using CRM.Medical.Application.Features.Appointments.DTOs;

namespace CRM.Medical.Application.Features.Appointments.Services;

public interface IAppointmentService
{
    Task<IReadOnlyList<AppointmentDto>> ListAsync(
        DateTime? fromUtc,
        DateTime? toUtc,
        string? userId,
        string? status,
        CancellationToken cancellationToken);

    Task<AppointmentDto> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<AppointmentDto> CreateAsync(CreateAppointmentCommand command, CancellationToken cancellationToken);

    Task UpdateAsync(UpdateAppointmentCommand command, CancellationToken cancellationToken);

    Task CancelAsync(int id, CancellationToken cancellationToken);
}
