using CRM.Medical.Application.Authorization;
using CRM.Medical.Application.Common.Responses;
using CRM.Medical.Application.Exceptions;
using CRM.Medical.Application.Features.TestRequests.DTOs;
using CRM.Medical.Domain.Entities;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.MedicalWorkflow;

/// <summary>Reads test requests grouped the way they were submitted: one entry with many tests.</summary>
public sealed class TestRequestReader(MedicalDbContext db, IAccessPolicyEvaluator accessPolicyEvaluator)
{
    public async Task<PagedResult<GroupedTestRequestDto>> ListAsync(
        int page,
        int pageSize,
        string? search,
        CancellationToken cancellationToken)
    {
        var (normalizedPage, normalizedPageSize) = PaginationDefaults.Normalize(page, pageSize);
        var visible = await accessPolicyEvaluator.ApplyAsync(
            db.TestRequests.AsNoTracking(), "test_requests", "read", cancellationToken);

        // Groups are not stored, so they are found on the bare rows; names, tests and schemas
        // are loaded only for the requested page.
        var groups = (await visible.ApplyTestRequestSearch(search, db).ToListAsync(cancellationToken))
            .GroupBy(TestRequestMapping.BuildGroupKey)
            .OrderByDescending(group => group.Key.RequestDate)
            .ThenByDescending(group => group.Key.CreatedAt)
            .Select(group => group.Select(request => request.Id).ToList())
            .ToList();

        var pageGroups = groups
            .Skip((normalizedPage - 1) * normalizedPageSize)
            .Take(normalizedPageSize)
            .ToList();
        var pageIds = pageGroups.SelectMany(ids => ids).ToList();
        var rows = await WithDetails()
            .Where(r => pageIds.Contains(r.Id))
            .ToDictionaryAsync(r => r.Id, cancellationToken);
        var userNames = await GetUserNamesAsync(rows.Values, cancellationToken);

        return new PagedResult<GroupedTestRequestDto>
        {
            Items = pageGroups
                .Select(ids => ids.Where(rows.ContainsKey).Select(id => rows[id]).ToList())
                .Where(group => group.Count > 0)
                .Select(group => TestRequestMapping.MapGroup(group, userNames))
                .ToList(),
            Page = normalizedPage,
            PageSize = normalizedPageSize,
            TotalCount = groups.Count
        };
    }

    public async Task<GroupedTestRequestDto> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await WithDetails().FirstOrDefaultAsync(r => r.Id == id, cancellationToken)
            ?? throw new ApplicationNotFoundException($"Test request '{id}' was not found.");

        if (!await accessPolicyEvaluator.CanAccessAsync(entity, "test_requests", "read", cancellationToken))
            throw new ApplicationForbiddenException("You cannot access this test request.");

        var group = await WithDetails()
            .Where(r =>
                r.CreatedAt == entity.CreatedAt &&
                r.CreatedByUserId == entity.CreatedByUserId &&
                r.RequestDate == entity.RequestDate &&
                r.Status == entity.Status &&
                r.TotalAmount == entity.TotalAmount &&
                r.Notes == entity.Notes &&
                r.DoctorId == entity.DoctorId &&
                r.LabClientId == entity.LabClientId &&
                r.DirectPatientId == entity.DirectPatientId &&
                r.ExternalPatientId == entity.ExternalPatientId)
            .ToListAsync(cancellationToken);

        return await MapGroupAsync(group, cancellationToken);
    }

    public async Task<GroupedTestRequestDto> MapGroupAsync(
        IReadOnlyCollection<TestRequest> group,
        CancellationToken cancellationToken) =>
        TestRequestMapping.MapGroup(group, await GetUserNamesAsync(group, cancellationToken));

    private IQueryable<TestRequest> WithDetails() =>
        db.TestRequests.AsNoTracking().Include(r => r.MedicalTest).Include(r => r.ExternalPatient);

    private async Task<IReadOnlyDictionary<string, string>> GetUserNamesAsync(
        IEnumerable<TestRequest> requests,
        CancellationToken cancellationToken)
    {
        var ids = requests
            .SelectMany(r => new[] { r.DoctorId, r.LabClientId, r.DirectPatientId })
            .Where(id => !string.IsNullOrWhiteSpace(id))
            .Distinct(StringComparer.Ordinal)
            .ToArray();

        return await db.Users.AsNoTracking()
            .Where(user => ids.Contains(user.Id))
            .ToDictionaryAsync(user => user.Id, user => user.FullName, StringComparer.Ordinal, cancellationToken);
    }
}
