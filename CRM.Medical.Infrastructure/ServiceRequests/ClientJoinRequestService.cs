using CRM.Medical.Application.Authorization;
using CRM.Medical.Application.Common.Responses;
using CRM.Medical.Application.Exceptions;
using CRM.Medical.Application.Features.ServiceRequests.CQRS;
using CRM.Medical.Application.Features.ServiceRequests.DTOs;
using CRM.Medical.Application.Features.ServiceRequests.Services;
using CRM.Medical.Domain.Entities.ServiceRequests;
using CRM.Medical.Infrastructure.Common;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.ServiceRequests;

public sealed class ClientJoinRequestService(
    MedicalDbContext db,
    IAccessPolicyEvaluator accessPolicyEvaluator) : IClientJoinRequestService
{
    public async Task<ServiceRequestSubmissionResponseDto> SubmitAsync(SubmitClientJoinRequestCommand command, CancellationToken cancellationToken)
    {
        ServiceRequestRules.ValidateEmail(command.Email);
        db.ClientJoinRequests.Add(new ClientJoinRequest
        {
            ManagerName = InputGuard.Required(command.ManagerName, "Manager name"),
            LabName = InputGuard.Required(command.LabName, "Lab name"),
            MobileNumber = InputGuard.Required(command.MobileNumber, "Mobile number"),
            Email = command.Email.Trim(),
            Address = InputGuard.Required(command.Address, "Address"),
            AdditionalInfo = InputGuard.TrimToNull(command.AdditionalInfo),
            Status = "New"
        });

        await db.SaveChangesAsync(cancellationToken);
        return new ServiceRequestSubmissionResponseDto(ServiceRequestRules.MutawaliSuccessMessage);
    }

    public async Task<PagedResult<ClientJoinRequestDto>> ListAsync(
        int page,
        int pageSize,
        string? status,
        CancellationToken cancellationToken)
    {
        var query = await accessPolicyEvaluator.ApplyAsync(
            db.ClientJoinRequests.AsNoTracking(),
            "client_join_requests",
            "read",
            cancellationToken);
        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(r => r.Status == status.Trim());

        return await query
            .OrderByDescending(r => r.CreatedAt)
            .ToPagedResultAsync(page, pageSize, ServiceRequestMapping.MapClientJoinRequest, cancellationToken);
    }

    public async Task<ClientJoinRequestDto> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var query = await accessPolicyEvaluator.ApplyAsync(
            db.ClientJoinRequests.AsNoTracking(),
            "client_join_requests",
            "read",
            cancellationToken);
        var entity = await query.FirstOrDefaultAsync(r => r.Id == id, cancellationToken)
            ?? throw new ApplicationNotFoundException($"Client join request '{id}' was not found.");
        return ServiceRequestMapping.MapClientJoinRequest(entity);
    }

    public async Task<ClientJoinRequestDto> UpdateStatusAsync(
        int id,
        string status,
        string? notes,
        CancellationToken cancellationToken)
    {
        ServiceRequestRules.ValidateStatus(status, ServiceRequestRules.RequestStatuses);
        var entity = await db.ClientJoinRequests.FirstOrDefaultAsync(r => r.Id == id, cancellationToken)
            ?? throw new ApplicationNotFoundException($"Client join request '{id}' was not found.");
        await accessPolicyEvaluator.RequireAccessAsync(entity, "client_join_requests", "update", "resource", cancellationToken);

        entity.Status = status.Trim();
        entity.Notes = InputGuard.TrimToNull(notes);
        await db.SaveChangesAsync(cancellationToken);
        return ServiceRequestMapping.MapClientJoinRequest(entity);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await db.ClientJoinRequests.FirstOrDefaultAsync(r => r.Id == id, cancellationToken)
            ?? throw new ApplicationNotFoundException($"Client join request '{id}' was not found.");
        await accessPolicyEvaluator.RequireAccessAsync(entity, "client_join_requests", "delete", "resource", cancellationToken);

        db.ClientJoinRequests.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
    }
}
