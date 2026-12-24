using CRM.Medical.Application.Abstractions;
using CRM.Medical.Application.Authorization;
using CRM.Medical.Application.Common.Responses;
using CRM.Medical.Application.Exceptions;
using CRM.Medical.Application.Features.ExternalPatients.CQRS;
using CRM.Medical.Application.Features.ExternalPatients.DTOs;
using CRM.Medical.Application.Features.ExternalPatients.Services;
using CRM.Medical.Application.Features.MedicalWorkflow;
using CRM.Medical.Application.Features.Users.Constants;
using CRM.Medical.Domain.Entities;
using CRM.Medical.Infrastructure.Common;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.MedicalWorkflow;

public sealed class ExternalPatientService(
    MedicalDbContext db,
    ICurrentUserAccessor currentUser,
    UserManager<User> userManager,
    IAccessPolicyEvaluator accessPolicyEvaluator) : IExternalPatientService
{
    public async Task<PagedResult<ExternalPatientDto>> ListAsync(
        int page,
        int pageSize,
        string? search,
        CancellationToken cancellationToken)
    {
        MedicalWorkflowAuthorization.RequireAuthenticatedUser(currentUser);

        var query = await accessPolicyEvaluator.ApplyAsync(db.ExternalPatients.AsNoTracking(), "external_patients", "read", cancellationToken);

        query = query.ApplyExternalPatientSearch(search);

        return await query
            .OrderByDescending(e => e.CreatedAt)
            .ToPagedResultAsync(page, pageSize, Map, cancellationToken);
    }

    public async Task<ExternalPatientDto> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        MedicalWorkflowAuthorization.RequireAuthenticatedUser(currentUser);

        var entity = await (await accessPolicyEvaluator.ApplyAsync(db.ExternalPatients.AsNoTracking(), "external_patients", "read", cancellationToken))
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken)
            ?? throw new ApplicationNotFoundException($"External patient '{id}' was not found.");

        return Map(entity);
    }


    public async Task<ExternalPatientDto> CreateAsync(CreateExternalPatientCommand command, CancellationToken cancellationToken)
    {
        MedicalWorkflowAuthorization.RequireAuthenticatedUser(currentUser);

        if (string.IsNullOrWhiteSpace(command.FullName))
            throw new ApplicationBadRequestException("Full name is required.");
        if (string.IsNullOrWhiteSpace(command.Gender))
            throw new ApplicationBadRequestException("Gender is required.");
        if (string.IsNullOrWhiteSpace(command.PhoneNumber))
            throw new ApplicationBadRequestException("Phone number is required.");

        var entity = new ExternalPatient
        {
            FullName = command.FullName.Trim(),
            Age = command.Age,
            Gender = command.Gender.Trim(),
            PhoneNumber = command.PhoneNumber.Trim(),
            ExternalId = InputGuard.TrimToNull(command.ExternalId),
            CreatedByUserId = currentUser.GetRequiredUserId()
        };

        await accessPolicyEvaluator.RequireAccessAsync(entity, "external_patients", "create", "external patient", cancellationToken);

        db.ExternalPatients.Add(entity);
        await db.SaveChangesAsync(cancellationToken);

        return Map(entity);
    }

    public async Task LinkToDirectPatientAsync(int externalPatientId, string directPatientUserId, CancellationToken cancellationToken)
    {
        MedicalWorkflowAuthorization.RequireAuthenticatedUser(currentUser);

        if (string.IsNullOrWhiteSpace(directPatientUserId))
            throw new ApplicationBadRequestException("DirectPatientUserId is required.");

        directPatientUserId = directPatientUserId.Trim();

        var patient = await userManager.FindByIdAsync(directPatientUserId)
            ?? throw new ApplicationBadRequestException("Direct patient was not found.");

        if (!await userManager.IsInRoleAsync(patient, UserRoles.Patient))
            throw new ApplicationBadRequestException("The user must be a patient account.");

        var entity = await db.ExternalPatients.FirstOrDefaultAsync(e => e.Id == externalPatientId, cancellationToken)
            ?? throw new ApplicationNotFoundException($"External patient '{externalPatientId}' was not found.");

        await accessPolicyEvaluator.RequireAccessAsync(entity, "external_patients", "update", "external patient", cancellationToken);

        entity.LinkToDirectPatient(directPatientUserId);
        await db.SaveChangesAsync(cancellationToken);
    }

    private static ExternalPatientDto Map(ExternalPatient e) =>
        new(e.Id, e.FullName, e.Age, e.Gender, e.PhoneNumber, e.ExternalId, e.LinkedDirectPatientId, e.CreatedAt);
}
