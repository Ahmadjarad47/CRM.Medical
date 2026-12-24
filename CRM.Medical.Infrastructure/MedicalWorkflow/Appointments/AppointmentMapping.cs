using CRM.Medical.Application.Features.Appointments.DTOs;
using CRM.Medical.Domain.Entities;

namespace CRM.Medical.Infrastructure.MedicalWorkflow;

internal static class AppointmentMapping
{
    public static AppointmentDto Map(Appointment entity) =>
        new(
            entity.Id,
            entity.AvailabilityId,
            entity.TestRequestId,
            entity.ProviderUserId,
            entity.StartTime,
            entity.EndTime,
            entity.Status,
            entity.PatientLocationType,
            entity.Age,
            entity.Gender,
            entity.PatientLatitude,
            entity.PatientLongitude,
            entity.Notes,
            entity.AttachmentUrl,
            entity.CreatedByUserId,
            entity.CreatedAt,
            entity.UpdatedAt);
}
