using CRM.Medical.Application.Abstractions;
using CRM.Medical.Application.Authorization;
using CRM.Medical.Application.Common.Responses;
using CRM.Medical.Application.Exceptions;
using CRM.Medical.Application.Features.MedicalWorkflow;
using CRM.Medical.Application.Features.TestResults.CQRS;
using CRM.Medical.Application.Features.TestResults.DTOs;
using CRM.Medical.Application.Features.TestResults.Services;
using CRM.Medical.Domain.Entities;
using CRM.Medical.Infrastructure.Common;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.MedicalWorkflow;

public sealed class TestResultService(
    MedicalDbContext db,
    ICurrentUserAccessor currentUser,
    IAccessPolicyEvaluator accessPolicyEvaluator,
    TestResultReader reader,
    TestResultNotifier notifier) : ITestResultService
{
    public Task<PagedResult<TestResultDto>> ListAsync(
        int page,
        int pageSize,
        string? search,
        int? testRequestId,
        CancellationToken cancellationToken)
    {
        MedicalWorkflowAuthorization.RequireAuthenticatedUser(currentUser);
        return reader.ListAsync(page, pageSize, search, testRequestId, cancellationToken);
    }

    public async Task<TestResultDto> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        MedicalWorkflowAuthorization.RequireAuthenticatedUser(currentUser);

        var entity = await db.TestResults.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id, cancellationToken)
            ?? throw new ApplicationNotFoundException($"Test result '{id}' was not found.");

        var request = await db.TestRequests.AsNoTracking().FirstAsync(r => r.Id == entity.TestRequestId, cancellationToken);
        await EnsureCanReadAsync(request, cancellationToken);

        return await reader.MapAsync(entity, request, cancellationToken);
    }

    public async Task<TestResultDto> GetByTestRequestIdAsync(int testRequestId, CancellationToken cancellationToken)
    {
        MedicalWorkflowAuthorization.RequireAuthenticatedUser(currentUser);

        var request = await db.TestRequests.AsNoTracking().FirstOrDefaultAsync(r => r.Id == testRequestId, cancellationToken)
            ?? throw new ApplicationNotFoundException($"Test request '{testRequestId}' was not found.");

        await EnsureCanReadAsync(request, cancellationToken);

        var entity = await db.TestResults.AsNoTracking().FirstOrDefaultAsync(r => r.TestRequestId == testRequestId, cancellationToken)
            ?? throw new ApplicationNotFoundException("No result exists for this test request.");

        return await reader.MapAsync(entity, request, cancellationToken);
    }

    public async Task<TestResultDto> CreateAsync(CreateTestResultCommand command, CancellationToken cancellationToken)
    {
        MedicalWorkflowAuthorization.RequireAuthenticatedUser(currentUser);

        var request = await db.TestRequests.FirstOrDefaultAsync(r => r.Id == command.TestRequestId, cancellationToken)
            ?? throw new ApplicationNotFoundException($"Test request '{command.TestRequestId}' was not found.");

        await accessPolicyEvaluator.RequireAccessAsync(request, "test_results", "create", "test result", cancellationToken);

        var exists = await db.TestResults.AnyAsync(r => r.TestRequestId == command.TestRequestId, cancellationToken);
        if (exists)
            throw new ApplicationConflictException("A result already exists for this test request.");

        var userId = currentUser.GetRequiredUserId();
        var entity = new TestResult
        {
            TestRequestId = command.TestRequestId,
            ResultDate = command.ResultDate,
            ResultData = command.ResultData,
            PdfUrl = InputGuard.TrimToNull(command.PdfUrl),
            Status = command.Status.Trim(),
            CreatedByUserId = userId
        };

        db.TestResults.Add(entity);
        await db.SaveChangesAsync(cancellationToken);

        await notifier.NotifyCreatedAsync(entity, request, cancellationToken);
        if (!string.IsNullOrWhiteSpace(entity.PdfUrl))
            await notifier.NotifyReportReadyAsync(entity, request, cancellationToken);

        return await reader.MapAsync(entity, request, cancellationToken);
    }

    public async Task UpdateAsync(UpdateTestResultCommand command, CancellationToken cancellationToken)
    {
        MedicalWorkflowAuthorization.RequireAuthenticatedUser(currentUser);

        var entity = await db.TestResults.FirstOrDefaultAsync(r => r.Id == command.Id, cancellationToken)
            ?? throw new ApplicationNotFoundException($"Test result '{command.Id}' was not found.");

        var request = await db.TestRequests.AsNoTracking().FirstAsync(r => r.Id == entity.TestRequestId, cancellationToken);
        var canUpdate = await accessPolicyEvaluator.CanAccessAsync(request, "test_results", "update", cancellationToken);
        if (!canUpdate)
            throw new ApplicationForbiddenException("You cannot modify this test result.");

        var previousPdfUrl = entity.PdfUrl;
        entity.ResultDate = command.ResultDate;
        entity.ResultData = command.ResultData;
        entity.PdfUrl = InputGuard.TrimToNull(command.PdfUrl);
        entity.Status = command.Status.Trim();

        await db.SaveChangesAsync(cancellationToken);

        if (string.IsNullOrWhiteSpace(previousPdfUrl) && !string.IsNullOrWhiteSpace(entity.PdfUrl))
            await notifier.NotifyReportReadyAsync(entity, request, cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        MedicalWorkflowAuthorization.RequireAuthenticatedUser(currentUser);

        var entity = await db.TestResults.FirstOrDefaultAsync(r => r.Id == id, cancellationToken)
            ?? throw new ApplicationNotFoundException($"Test result '{id}' was not found.");

        var request = await db.TestRequests.AsNoTracking().FirstAsync(r => r.Id == entity.TestRequestId, cancellationToken);
        await accessPolicyEvaluator.RequireAccessAsync(request, "test_results", "delete", "test result", cancellationToken);

        db.TestResults.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureCanReadAsync(TestRequest request, CancellationToken cancellationToken)
    {
        if (!await accessPolicyEvaluator.CanAccessAsync(request, "test_requests", "read", cancellationToken))
            throw new ApplicationForbiddenException("You cannot access this test request.");
    }
}
