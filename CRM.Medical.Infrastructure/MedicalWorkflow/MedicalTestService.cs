using CRM.Medical.Application.Abstractions;
using CRM.Medical.Application.Authorization;
using CRM.Medical.Application.Common.Responses;
using CRM.Medical.Application.Exceptions;
using CRM.Medical.Application.Features.MedicalTests.CQRS;
using CRM.Medical.Application.Features.MedicalTests.DTOs;
using CRM.Medical.Application.Features.MedicalTests.Services;
using CRM.Medical.Application.Features.MedicalWorkflow;
using CRM.Medical.Domain.Entities;
using CRM.Medical.Domain.Enums;
using CRM.Medical.Infrastructure.Common;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.MedicalWorkflow;

public sealed class MedicalTestService(MedicalDbContext db, ICurrentUserAccessor user, IAccessPolicyEvaluator accessPolicyEvaluator)
    : IMedicalTestService
{
    public async Task<PagedResult<MedicalTestDto>> ListAsync(
        int page,
        int pageSize,
        string? search,
        int? categoryMedicalId,
        CancellationToken cancellationToken)
    {
        var query = await accessPolicyEvaluator.ApplyAsync(
            db.MedicalTests.AsNoTracking().Include(t => t.CategoryMedical),
            "medical_tests",
            "read",
            cancellationToken);

        if (categoryMedicalId is not null)
            query = query.Where(t => t.CategoryMedicalId == categoryMedicalId.Value);

        query = query.ApplyMedicalTestSearch(search);

        return await query
            .OrderBy(t => t.Id)
            .ToPagedResultAsync(page, pageSize, MedicalTestMapping.Map, cancellationToken);
    }

    public async Task<MedicalTestDto> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await (await accessPolicyEvaluator.ApplyAsync(
                db.MedicalTests.AsNoTracking().Include(t => t.CategoryMedical),
                "medical_tests",
                "read",
                cancellationToken))
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken)
            ?? throw new ApplicationNotFoundException($"Medical test '{id}' was not found.");

        return MedicalTestMapping.Map(entity);
    }

    public async Task<MedicalTestDto> CreateAsync(CreateMedicalTestCommand command, CancellationToken cancellationToken)
    {
        await EnsureCategoryMedicalExistsAsync(command.CategoryMedicalId, cancellationToken);

        var userId = user.GetRequiredUserId();
        var entity = new MedicalTest
        {
            NameAr = command.NameAr.Trim(),
            NameEn = command.NameEn.Trim(),
            Price = command.Price,
            CategoryMedicalId = command.CategoryMedicalId,
            SampleType = command.SampleType.Trim(),
            ParameterSchema = command.ParameterSchema,
            Status = command.Status,
            CreatedByUserId = userId
        };

        await accessPolicyEvaluator.RequireAccessAsync(entity, "medical_tests", "create", "medical test", cancellationToken);

        db.MedicalTests.Add(entity);
        await db.SaveChangesAsync(cancellationToken);

        await db.Entry(entity).Reference(t => t.CategoryMedical).LoadAsync(cancellationToken);

        return MedicalTestMapping.Map(entity);
    }

    public async Task UpdateAsync(UpdateMedicalTestCommand command, CancellationToken cancellationToken)
    {
        await EnsureCategoryMedicalExistsAsync(command.CategoryMedicalId, cancellationToken);

        var entity = await FindForChangeAsync(command.Id, "update", "medical test", cancellationToken);

        entity.NameAr = command.NameAr.Trim();
        entity.NameEn = command.NameEn.Trim();
        entity.Price = command.Price;
        entity.CategoryMedicalId = command.CategoryMedicalId;
        entity.SampleType = command.SampleType.Trim();
        entity.ParameterSchema = command.ParameterSchema;
        entity.Status = command.Status;

        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        MedicalWorkflowAuthorization.RequireAuthenticatedUser(user);

        var entity = await FindForChangeAsync(id, "delete", "medical test", cancellationToken);

        var inUse = await db.TestRequests.AnyAsync(r => r.MedicalTestId == id, cancellationToken);
        if (inUse)
            throw new ApplicationConflictException("Cannot delete a medical test that has test requests.");

        db.MedicalTests.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task ToggleStatusAsync(int id, MedicalTestStatus status, CancellationToken cancellationToken)
    {
        var entity = await FindForChangeAsync(id, "update", "medical test status", cancellationToken);

        entity.Status = status;
        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task<MedicalTest> FindForChangeAsync(
        int id,
        string action,
        string label,
        CancellationToken cancellationToken)
    {
        var entity = await db.MedicalTests.FirstOrDefaultAsync(t => t.Id == id, cancellationToken)
            ?? throw new ApplicationNotFoundException($"Medical test '{id}' was not found.");
        await accessPolicyEvaluator.RequireAccessAsync(entity, "medical_tests", action, label, cancellationToken);
        return entity;
    }

    private async Task EnsureCategoryMedicalExistsAsync(int categoryMedicalId, CancellationToken cancellationToken)
    {
        var exists = await db.CategoryMedical.AnyAsync(c => c.Id == categoryMedicalId, cancellationToken);
        if (!exists)
            throw new ApplicationNotFoundException($"Medical category '{categoryMedicalId}' was not found.");
    }
}
