using CRM.Medical.Application.Abstractions;
using CRM.Medical.Application.Authorization;
using CRM.Medical.Application.Common.Responses;
using CRM.Medical.Application.Exceptions;
using CRM.Medical.Application.Features.MedicalWorkflow;
using CRM.Medical.Application.Features.TestRequests.CQRS;
using CRM.Medical.Application.Features.TestRequests.DTOs;
using CRM.Medical.Application.Features.TestRequests.Services;
using CRM.Medical.Domain.Entities;
using CRM.Medical.Infrastructure.Common;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.MedicalWorkflow;

public sealed class TestRequestService(
    MedicalDbContext db,
    ICurrentUserAccessor currentUser,
    IAccessPolicyEvaluator accessPolicyEvaluator,
    TestRequestReader reader,
    TestRequestPatientValidator patientValidator,
    TestRequestNotifier notifier) : ITestRequestService
{
    private const string Resource = "test_requests";

    public Task<PagedResult<GroupedTestRequestDto>> ListAsync(
        int page,
        int pageSize,
        string? search,
        CancellationToken cancellationToken)
    {
        MedicalWorkflowAuthorization.RequireAuthenticatedUser(currentUser);
        return reader.ListAsync(page, pageSize, search, cancellationToken);
    }

    public Task<GroupedTestRequestDto> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        MedicalWorkflowAuthorization.RequireAuthenticatedUser(currentUser);
        return reader.GetByIdAsync(id, cancellationToken);
    }

    public async Task<GroupedTestRequestDto> CreateAsync(
        CreateTestRequestCommand command,
        CancellationToken cancellationToken)
    {
        MedicalWorkflowAuthorization.RequireAuthenticatedUser(currentUser);
        if (command.MedicalTestIds.Count == 0)
            throw new ApplicationBadRequestException("At least one medicalTestId is required.");

        await patientValidator.ValidatePatientSubjectAsync(
            command.DirectPatientId, command.ExternalPatientId, cancellationToken);

        var testIds = command.MedicalTestIds.Distinct().ToList();
        var tests = await db.MedicalTests
            .Where(t => testIds.Contains(t.Id))
            .ToDictionaryAsync(t => t.Id, cancellationToken);

        var entities = new List<TestRequest>(testIds.Count);
        foreach (var testId in testIds)
        {
            if (!tests.TryGetValue(testId, out var test))
                throw new ApplicationBadRequestException($"Medical test '{testId}' was not found.");

            var entity = BuildEntity(command, test);
            await accessPolicyEvaluator.RequireAccessAsync(
                entity, Resource, "create", "test request", cancellationToken);
            entities.Add(entity);
        }

        db.TestRequests.AddRange(entities);
        await db.SaveChangesAsync(cancellationToken);
        await notifier.NotifyCreatedAsync(entities[0], cancellationToken);

        if (command.ExternalPatientId is { } patientId)
            await db.ExternalPatients.Where(p => p.Id == patientId).LoadAsync(cancellationToken);
        return await reader.MapGroupAsync(entities, cancellationToken);
    }

    public async Task UpdateAsync(UpdateTestRequestCommand command, CancellationToken cancellationToken)
    {
        var entity = await FindForChangeAsync(command.Id, "update", "modify", cancellationToken);
        await patientValidator.ValidatePatientSubjectAsync(
            InputGuard.TrimToNull(command.DirectPatientId), command.ExternalPatientId, cancellationToken);

        var previousStatus = entity.Status;
        entity.DoctorId = InputGuard.TrimToNull(command.DoctorId);
        entity.LabClientId = InputGuard.TrimToNull(command.LabClientId);
        entity.DirectPatientId = InputGuard.TrimToNull(command.DirectPatientId);
        entity.ExternalPatientId = command.ExternalPatientId;
        entity.RequestDate = command.RequestDate;
        entity.Status = command.Status.Trim();
        entity.TotalAmount = command.TotalAmount;
        entity.Notes = InputGuard.TrimToNull(command.Notes);
        entity.Metadata = command.Metadata;
        await db.SaveChangesAsync(cancellationToken);

        if (!string.Equals(previousStatus, entity.Status, StringComparison.OrdinalIgnoreCase))
            await notifier.NotifyStatusChangedAsync(entity, cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        db.TestRequests.Remove(await FindForChangeAsync(id, "delete", "delete", cancellationToken));
        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task<TestRequest> FindForChangeAsync(
        int id,
        string action,
        string verb,
        CancellationToken cancellationToken)
    {
        MedicalWorkflowAuthorization.RequireAuthenticatedUser(currentUser);
        MedicalWorkflowAuthorization.DenyPatientMutations(currentUser);

        var entity = await db.TestRequests
            .Include(r => r.MedicalTest)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken)
            ?? throw new ApplicationNotFoundException($"Test request '{id}' was not found.");

        if (!await accessPolicyEvaluator.CanAccessAsync(entity, Resource, action, cancellationToken))
            throw new ApplicationForbiddenException($"You cannot {verb} this test request.");
        return entity;
    }

    private TestRequest BuildEntity(CreateTestRequestCommand command, MedicalTest test) => new()
    {
        MedicalTestId = test.Id,
        MedicalTest = test,
        RequestDate = command.RequestDate,
        Status = command.Status.Trim(),
        TotalAmount = command.TotalAmount,
        Notes = InputGuard.TrimToNull(command.Notes),
        Metadata = command.Metadata,
        DoctorId = InputGuard.TrimToNull(command.DoctorId),
        LabClientId = InputGuard.TrimToNull(command.LabClientId),
        DirectPatientId = InputGuard.TrimToNull(command.DirectPatientId),
        ExternalPatientId = command.ExternalPatientId,
        CreatedByUserId = currentUser.GetRequiredUserId()
    };
}
