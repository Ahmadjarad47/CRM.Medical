using System.Linq.Expressions;
using CRM.Medical.Application.Authorization;
using CRM.Medical.Application.Common.Queries;
using CRM.Medical.Application.Common.Responses;
using CRM.Medical.Application.Features.TestResults.DTOs;
using CRM.Medical.Domain.Entities;
using CRM.Medical.Infrastructure.Common;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.MedicalWorkflow;

/// <summary>Searches results within the requests the caller may see, and maps them.</summary>
public sealed class TestResultReader(MedicalDbContext db, IAccessPolicyEvaluator accessPolicyEvaluator)
{
    private static readonly IReadOnlyDictionary<string, Expression<Func<TestResult, string?>>> SearchFields =
        new Dictionary<string, Expression<Func<TestResult, string?>>>(StringComparer.OrdinalIgnoreCase)
        {
            ["status"] = r => r.Status,
            ["pdf"] = r => r.PdfUrl
        };

    private static readonly IReadOnlyDictionary<string, Func<string, Expression<Func<TestResult, bool>>?>> ExactSearchFields =
        new Dictionary<string, Func<string, Expression<Func<TestResult, bool>>?>>(StringComparer.OrdinalIgnoreCase)
        {
            ["id"] = token => SearchPredicates.WhenInt<TestResult>(token, value => r => r.Id == value),
            ["testrequestid"] = token => SearchPredicates.WhenInt<TestResult>(token, value => r => r.TestRequestId == value)
        };

    public async Task<PagedResult<TestResultDto>> ListAsync(
        int page,
        int pageSize,
        string? search,
        int? testRequestId,
        CancellationToken cancellationToken)
    {
        var (normalizedPage, normalizedPageSize) = PaginationDefaults.Normalize(page, pageSize);
        var scopedRequests = await accessPolicyEvaluator.ApplyAsync(db.TestRequests.AsNoTracking(), "test_requests", "read", cancellationToken);
        var textSearchFields = new Dictionary<string, Expression<Func<TestResult, string?>>>(SearchFields, StringComparer.OrdinalIgnoreCase)
        {
            ["createdbyname"] = r => (
                from tr in db.TestRequests
                join user in db.Users on tr.CreatedByUserId equals user.Id
                where tr.Id == r.TestRequestId
                select user.FullName).FirstOrDefault()
        };
        var query =
            from result in db.TestResults.AsNoTracking()
            join tr in scopedRequests on result.TestRequestId equals tr.Id
            select result;

        if (testRequestId is { } tid)
            query = query.Where(r => r.TestRequestId == tid);

        query = query.ApplyAdvancedSearch(
            search,
            textSearchFields,
            ExactSearchFields,
            token => SearchPredicates.WhenInt<TestResult>(token, value => r => r.Id == value || r.TestRequestId == value),
            r => r.Status,
            r => r.PdfUrl,
            r => (
                from tr in db.TestRequests
                join user in db.Users on tr.CreatedByUserId equals user.Id
                where tr.Id == r.TestRequestId
                select user.FullName).FirstOrDefault());

        var totalCount = await query.CountAsync(cancellationToken);
        var rows = await (
            from result in query
            join tr in scopedRequests on result.TestRequestId equals tr.Id
            join createdBy in db.Users.AsNoTracking() on tr.CreatedByUserId equals createdBy.Id into createdByUsers
            from createdBy in createdByUsers.DefaultIfEmpty()
            orderby result.ResultDate descending
            select new
            {
                Result = result,
                TestRequestCreatedByUserId = tr.CreatedByUserId,
                TestRequestCreatedByFullName = createdBy == null ? null : createdBy.FullName
            })
            .ApplyPagination(normalizedPage, normalizedPageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<TestResultDto>
        {
            Items = rows
                .Select(r => Map(r.Result, r.TestRequestCreatedByUserId, r.TestRequestCreatedByFullName))
                .ToList(),
            Page = normalizedPage,
            PageSize = normalizedPageSize,
            TotalCount = totalCount
        };
    }

    private Task<string?> GetUserFullNameAsync(string? userId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return Task.FromResult<string?>(null);

        return db.Users
            .AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => u.FullName)
            .FirstOrDefaultAsync(cancellationToken);
    }

    private static TestResultDto Map(
        TestResult e,
        string? testRequestCreatedByUserId,
        string? testRequestCreatedByFullName) =>
        new(
            e.Id,
            e.TestRequestId,
            testRequestCreatedByUserId,
            testRequestCreatedByFullName,
            testRequestCreatedByFullName,
            e.ResultDate,
            MedicalWorkflowJson.ToJsonElement(e.ResultData),
            e.PdfUrl,
            e.Status,
            e.CreatedAt,
            e.UpdatedAt);

    /// <summary>Maps a result together with the name of whoever created its request.</summary>
    public async Task<TestResultDto> MapAsync(TestResult result, TestRequest request, CancellationToken cancellationToken) =>
        Map(result, request.CreatedByUserId, await GetUserFullNameAsync(request.CreatedByUserId, cancellationToken));
}
