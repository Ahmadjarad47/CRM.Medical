using CRM.Medical.Application.Exceptions;
using CRM.Medical.Domain.Entities;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.MedicalWorkflow;

/// <summary>A request is for one patient: a patient account or an external patient, never both.</summary>
public sealed class TestRequestPatientValidator(MedicalDbContext db, UserManager<User> userManager)
{
    public async Task ValidatePatientSubjectAsync(string? directPatientId, int? externalPatientId, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(directPatientId) && externalPatientId.HasValue)
            throw new ApplicationBadRequestException("Specify either DirectPatientId or ExternalPatientId, not both.");

        await ValidateDirectPatientAsync(
            directPatientId is null ? null : directPatientId.Trim(),
            cancellationToken);

        await ValidateExternalPatientAsync(externalPatientId, cancellationToken);
    }

    private async Task ValidateDirectPatientAsync(string? directPatientId, CancellationToken cancellationToken)
    {
        if (directPatientId is null)
            return;

        var patient = await userManager.FindByIdAsync(directPatientId);
        if (patient is null)
            throw new ApplicationBadRequestException("Direct patient was not found.");

        if (!await userManager.IsInRoleAsync(patient, "Patient"))
            throw new ApplicationBadRequestException("DirectPatientId must reference a patient account.");
    }

    private async Task ValidateExternalPatientAsync(int? externalPatientId, CancellationToken cancellationToken)
    {
        if (!externalPatientId.HasValue)
            return;

        var exists = await db.ExternalPatients.AnyAsync(e => e.Id == externalPatientId.Value, cancellationToken);
        if (!exists)
            throw new ApplicationBadRequestException($"External patient '{externalPatientId.Value}' was not found.");
    }
}
