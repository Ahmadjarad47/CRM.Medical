using CRM.Medical.Application.Exceptions;
using CRM.Medical.Application.Features.Insurance.CQRS;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.Insurance;

/// <summary>Checks a patient's insurance submission before anything is uploaded or stored.</summary>
public sealed class InsuranceSubmissionValidator(MedicalDbContext db)
{
    public async Task ValidateAsync(SubmitInsuranceApprovalRequestCommand command, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(command.PatientId))
            throw new ApplicationUnauthorizedException("Unable to identify the current patient.");
        if (!await db.Users.AnyAsync(u => u.Id == command.PatientId, cancellationToken))
            throw new ApplicationNotFoundException($"Patient '{command.PatientId}' was not found.");

        if (command.InsuranceCompanyId is { } companyId
            && !await db.InsuranceCompanies.AnyAsync(x => x.Id == companyId && x.IsActive, cancellationToken))
        {
            throw new ApplicationBadRequestException("The selected insurance company is not available.");
        }

        if (command.InsuranceCardImage is null)
            throw new ApplicationBadRequestException("Insurance card image is required.");
        if (command.PrescriptionImage is null)
            throw new ApplicationBadRequestException("Prescription image is required.");
    }
}
