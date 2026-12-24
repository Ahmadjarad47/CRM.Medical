using CRM.Medical.Application.Abstractions;
using CRM.Medical.Application.Common.Storage;
using CRM.Medical.Application.Exceptions;
using CRM.Medical.Application.Features.Appointments.CQRS;
using CRM.Medical.Application.Features.Appointments.DTOs;
using CRM.Medical.Application.Features.Appointments.Services;
using CRM.Medical.Application.Features.MedicalWorkflow;
using CRM.Medical.Domain.Constants;
using CRM.Medical.Domain.Entities;
using CRM.Medical.Infrastructure.Common;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.MedicalWorkflow;

public sealed class AppointmentService(
    MedicalDbContext db,
    ICurrentUserAccessor currentUser,
    AppointmentReader reader,
    AppointmentAccess access,
    AppointmentBookingValidator bookingValidator,
    IFileStorageService fileStorage) : IAppointmentService
{
    private const string AttachmentFolder = "appointments";

    public Task<IReadOnlyList<AppointmentDto>> ListAsync(
        DateTime? fromUtc,
        DateTime? toUtc,
        string? userId,
        string? status,
        CancellationToken cancellationToken)
    {
        access.EnsureAllowedSchedulingRole();
        return reader.ListAsync(fromUtc, toUtc, userId, status, cancellationToken);
    }

    public async Task<AppointmentDto> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        AppointmentMapping.Map(await FindAccessibleAsync(id, cancellationToken));

    public async Task<AppointmentDto> CreateAsync(CreateAppointmentCommand command, CancellationToken cancellationToken)
    {
        MedicalWorkflowAuthorization.RequireAuthenticatedUser(currentUser);
        AppointmentRules.ValidatePatientLocation(
            command.PatientLocationType, command.PatientLatitude, command.PatientLongitude);
        AppointmentRules.ValidateTimeRange(command.StartTime, command.EndTime);

        var availability = await bookingValidator.GetAvailabilityAsync(command.AvailabilityId, cancellationToken);
        AppointmentRules.ValidateRequestedWindowMatchesAvailability(availability, command.StartTime, command.EndTime);
        if (command.TestRequestId is { } testRequestId)
            await bookingValidator.GetBookableTestRequestAsync(testRequestId, cancellationToken);
        await bookingValidator.EnsureNoAppointmentOverlapAsync(
            availability.UserId, command.StartTime, command.EndTime, null, cancellationToken);

        var entity = new Appointment
        {
            AvailabilityId = availability.Id,
            TestRequestId = command.TestRequestId,
            ProviderUserId = availability.UserId,
            StartTime = command.StartTime,
            EndTime = command.EndTime,
            Status = AppointmentStatuses.Scheduled,
            PatientLocationType = AppointmentRules.NormalizePatientLocationType(command.PatientLocationType),
            Age = command.Age,
            Gender = InputGuard.TrimToNull(command.Gender),
            PatientLatitude = command.PatientLatitude,
            PatientLongitude = command.PatientLongitude,
            Notes = InputGuard.TrimToNull(command.Notes),
            CreatedByUserId = currentUser.GetRequiredUserId()
        };
        if (command.Attachment is { Length: > 0 } attachment)
            entity.AttachmentUrl = await fileStorage.UploadFileAsync(attachment, AttachmentFolder, cancellationToken);

        db.Appointments.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return AppointmentMapping.Map(entity);
    }

    public async Task UpdateAsync(UpdateAppointmentCommand command, CancellationToken cancellationToken)
    {
        AppointmentRules.ValidatePatientLocation(
            command.PatientLocationType, command.PatientLatitude, command.PatientLongitude);

        var entity = await FindAccessibleAsync(command.Id, cancellationToken);
        if (entity.Status == AppointmentStatuses.Cancelled)
            throw new ApplicationBadRequestException("Cancelled appointments cannot be updated.");

        var availability = await bookingValidator.GetAvailabilityAsync(command.AvailabilityId, cancellationToken);
        var providerUserId = access.ResolveProviderUserIdFromAvailability(command.UserId, availability);

        var (startTime, endTime) = AppointmentRules.ResolveUpdatedWindow(entity, availability);

        var testRequest = await bookingValidator.GetBookableTestRequestAsync(command.TestRequestId, cancellationToken);
        await bookingValidator.EnsureProviderMatchesTestRequestAsync(testRequest, providerUserId);
        await bookingValidator.EnsureNoAppointmentOverlapAsync(
            providerUserId, startTime, endTime, command.Id, cancellationToken);

        entity.AvailabilityId = availability.Id;
        entity.TestRequestId = command.TestRequestId;
        entity.ProviderUserId = providerUserId;
        entity.StartTime = startTime;
        entity.EndTime = endTime;
        entity.PatientLocationType = AppointmentRules.NormalizePatientLocationType(command.PatientLocationType);
        entity.Age = command.Age;
        entity.Gender = InputGuard.TrimToNull(command.Gender);
        entity.PatientLatitude = command.PatientLatitude;
        entity.PatientLongitude = command.PatientLongitude;
        entity.Notes = InputGuard.TrimToNull(command.Notes);
        if (command.Attachment is { Length: > 0 } attachment)
            entity.AttachmentUrl = await fileStorage.UploadFileAsync(attachment, AttachmentFolder, cancellationToken);

        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task CancelAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await FindAccessibleAsync(id, cancellationToken);
        entity.Status = AppointmentStatuses.Cancelled;
        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task<Appointment> FindAccessibleAsync(int id, CancellationToken cancellationToken)
    {
        access.EnsureAllowedSchedulingRole();
        var entity = await db.Appointments.FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new ApplicationNotFoundException($"Appointment '{id}' was not found.");
        access.EnsureCanAccessAppointment(entity);
        return entity;
    }
}
