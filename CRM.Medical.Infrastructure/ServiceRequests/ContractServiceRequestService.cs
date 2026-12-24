using CRM.Medical.Application.Authorization;
using CRM.Medical.Application.Common.Responses;
using CRM.Medical.Application.Exceptions;
using CRM.Medical.Application.Features.ServiceRequests.CQRS;
using CRM.Medical.Application.Features.ServiceRequests.DTOs;
using CRM.Medical.Application.Features.ServiceRequests.Services;
using CRM.Medical.Domain.Entities.ServiceRequests;
using CRM.Medical.Domain.Enums;
using CRM.Medical.Infrastructure.Common;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.ServiceRequests;

public sealed class ContractServiceRequestService(
    MedicalDbContext db,
    IAccessPolicyEvaluator accessPolicyEvaluator) : IContractServiceRequestService
{
    public async Task<ServiceRequestSubmissionResponseDto> SubmitAsync(SubmitContractServiceRequestCommand command, CancellationToken cancellationToken)
    {
        if (command.ExpectedSubscribersCount < 0)
            throw new ApplicationBadRequestException("Expected subscribers count cannot be negative.");
        if (command.ContractType == ContractRequestType.Organization && string.IsNullOrWhiteSpace(command.OrganizationName))
            throw new ApplicationBadRequestException("Organization name is required for organization contracts.");
        ServiceRequestRules.ValidateEmail(command.Email);

        db.ContractServiceRequests.Add(new ContractServiceRequest
        {
            ContractType = command.ContractType,
            ResponsibleName = InputGuard.Required(command.ResponsibleName, "Responsible name"),
            OrganizationName = InputGuard.TrimToNull(command.OrganizationName),
            ExpectedSubscribersCount = command.ExpectedSubscribersCount,
            ContactNumber = InputGuard.Required(command.ContactNumber, "Contact number"),
            Email = command.Email.Trim(),
            Address = InputGuard.Required(command.Address, "Address"),
            ContractDuration = command.ContractDuration,
            AdditionalInfo = InputGuard.TrimToNull(command.AdditionalInfo),
            Status = "New"
        });

        await db.SaveChangesAsync(cancellationToken);
        return new ServiceRequestSubmissionResponseDto(ServiceRequestRules.MutawaliSuccessMessage);
    }

    public async Task<PagedResult<ContractServiceRequestDto>> ListAsync(
        int page,
        int pageSize,
        string? status,
        CancellationToken cancellationToken)
    {
        var query = await accessPolicyEvaluator.ApplyAsync(
            db.ContractServiceRequests.AsNoTracking(),
            "contract_service_requests",
            "read",
            cancellationToken);
        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(r => r.Status == status.Trim());

        return await query
            .OrderByDescending(r => r.CreatedAt)
            .ToPagedResultAsync(page, pageSize, ServiceRequestMapping.MapContractServiceRequest, cancellationToken);
    }

    public async Task<ContractServiceRequestDto> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var query = await accessPolicyEvaluator.ApplyAsync(
            db.ContractServiceRequests.AsNoTracking(),
            "contract_service_requests",
            "read",
            cancellationToken);
        var entity = await query.FirstOrDefaultAsync(r => r.Id == id, cancellationToken)
            ?? throw new ApplicationNotFoundException($"Contract service request '{id}' was not found.");
        return ServiceRequestMapping.MapContractServiceRequest(entity);
    }

    public async Task<ContractServiceRequestDto> UpdateStatusAsync(
        int id,
        string status,
        string? notes,
        CancellationToken cancellationToken)
    {
        ServiceRequestRules.ValidateStatus(status, ServiceRequestRules.RequestStatuses);
        var entity = await db.ContractServiceRequests.FirstOrDefaultAsync(r => r.Id == id, cancellationToken)
            ?? throw new ApplicationNotFoundException($"Contract service request '{id}' was not found.");
        await accessPolicyEvaluator.RequireAccessAsync(entity, "contract_service_requests", "update", "resource", cancellationToken);

        entity.Status = status.Trim();
        entity.Notes = InputGuard.TrimToNull(notes);
        await db.SaveChangesAsync(cancellationToken);
        return ServiceRequestMapping.MapContractServiceRequest(entity);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await db.ContractServiceRequests.FirstOrDefaultAsync(r => r.Id == id, cancellationToken)
            ?? throw new ApplicationNotFoundException($"Contract service request '{id}' was not found.");
        await accessPolicyEvaluator.RequireAccessAsync(entity, "contract_service_requests", "delete", "resource", cancellationToken);

        db.ContractServiceRequests.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
    }
}
