using CRM.Medical.Application.Abstractions;
using CRM.Medical.Application.Authorization;
using CRM.Medical.Application.Common.Responses;
using CRM.Medical.Application.Common.Storage;
using CRM.Medical.Application.Exceptions;
using CRM.Medical.Application.Features.CategoryMedical.CQRS;
using CRM.Medical.Application.Features.CategoryMedical.DTOs;
using CRM.Medical.Application.Features.CategoryMedical.Services;
using CRM.Medical.Domain.Entities;
using CRM.Medical.Infrastructure.Common;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.MedicalWorkflow;

public sealed class CategoryMedicalService(
    MedicalDbContext db,
    ICurrentUserAccessor user,
    IAccessPolicyEvaluator accessPolicyEvaluator,
    IFileStorageService fileStorage)
    : ICategoryMedicalService
{
    public async Task<PagedResult<CategoryMedicalDto>> ListAsync(
        int page,
        int pageSize,
        string? search,
        bool? activeOnly,
        CancellationToken cancellationToken)
    {
        var query = await accessPolicyEvaluator.ApplyAsync(
            db.CategoryMedical.AsNoTracking(),
            "category_medical",
            "read",
            cancellationToken);

        if (activeOnly == true)
            query = query.Where(c => c.IsActive);

        query = query.ApplyCategoryMedicalSearch(search);

        return await query
            .OrderBy(c => c.DisplayOrder)
            .ThenBy(c => c.Id)
            .ToPagedResultAsync(page, pageSize, CategoryMedicalMapping.Map, cancellationToken);
    }

    public async Task<IReadOnlyList<CategoryMedicalDto>> ListAllAsync(
        bool activeOnly,
        CancellationToken cancellationToken)
    {
        var query = await accessPolicyEvaluator.ApplyAsync(
            db.CategoryMedical.AsNoTracking(),
            "category_medical",
            "read",
            cancellationToken);

        if (activeOnly)
            query = query.Where(c => c.IsActive);

        var items = await query
            .OrderBy(c => c.DisplayOrder)
            .ThenBy(c => c.Id)
            .ToListAsync(cancellationToken);

        return items.Select(CategoryMedicalMapping.Map).ToList();
    }

    public async Task<CategoryMedicalDto> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await (await accessPolicyEvaluator.ApplyAsync(
                db.CategoryMedical.AsNoTracking(),
                "category_medical",
                "read",
                cancellationToken))
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken)
            ?? throw new ApplicationNotFoundException($"Medical category '{id}' was not found.");

        return CategoryMedicalMapping.Map(entity);
    }

    public async Task<CategoryMedicalDto> CreateAsync(CreateCategoryMedicalCommand command, CancellationToken cancellationToken)
    {
        var userId = user.GetRequiredUserId();
        var entity = new CategoryMedical
        {
            NameAr = command.NameAr.Trim(),
            NameEn = command.NameEn.Trim(),
            Description = command.Description?.Trim(),
            DisplayOrder = command.DisplayOrder,
            IsActive = command.IsActive,
            CreatedByUserId = userId
        };

        await accessPolicyEvaluator.RequireAccessAsync(entity, "category_medical", "create", "medical category", cancellationToken);

        if (command.Image is { Length: > 0 })
            entity.ImageUrl = await fileStorage.UploadImageAsync(command.Image, cancellationToken);

        db.CategoryMedical.Add(entity);
        await db.SaveChangesAsync(cancellationToken);

        return CategoryMedicalMapping.Map(entity);
    }

    public async Task UpdateAsync(UpdateCategoryMedicalCommand command, CancellationToken cancellationToken)
    {
        var entity = await FindForChangeAsync(command.Id, "update", cancellationToken);

        entity.NameAr = command.NameAr.Trim();
        entity.NameEn = command.NameEn.Trim();
        entity.Description = command.Description?.Trim();
        if (command.Image is { Length: > 0 })
            entity.ImageUrl = await fileStorage.UploadImageAsync(command.Image, cancellationToken);

        entity.DisplayOrder = command.DisplayOrder;
        entity.IsActive = command.IsActive;

        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await FindForChangeAsync(id, "delete", cancellationToken);

        var inUse = await db.MedicalTests.AnyAsync(t => t.CategoryMedicalId == id, cancellationToken);
        if (inUse)
            throw new ApplicationConflictException("Cannot delete a medical category that has medical tests.");

        db.CategoryMedical.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task<CategoryMedical> FindForChangeAsync(int id, string action, CancellationToken cancellationToken)
    {
        var entity = await db.CategoryMedical.FirstOrDefaultAsync(c => c.Id == id, cancellationToken)
            ?? throw new ApplicationNotFoundException($"Medical category '{id}' was not found.");
        await accessPolicyEvaluator.RequireAccessAsync(
            entity, "category_medical", action, "medical category", cancellationToken);
        return entity;
    }
}
