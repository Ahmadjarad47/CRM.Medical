using CRM.Medical.Application.Authorization;
using CRM.Medical.Application.Common.Responses;
using CRM.Medical.Application.Exceptions;
using CRM.Medical.Application.Features.Accounting.CQRS;
using CRM.Medical.Application.Features.Accounting.DTOs;
using CRM.Medical.Application.Features.Accounting.Services;
using CRM.Medical.Domain.Entities.Accounting;
using CRM.Medical.Infrastructure.Common;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.Accounting;

public sealed class LabAccountPaymentService(
    MedicalDbContext db,
    IAccessPolicyEvaluator accessPolicyEvaluator) : ILabAccountPaymentService
{
    public async Task<PagedResult<LabAccountPaymentDto>> ListPaymentsAsync(
        string? labClientId,
        DateTime? from,
        DateTime? to,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var query = db.LabAccountPayments.AsNoTracking().Include(p => p.LabClient).AsQueryable();
        query = await accessPolicyEvaluator.ApplyAsync(query, "lab_account_payments", "read", cancellationToken);
        if (!string.IsNullOrWhiteSpace(labClientId))
            query = query.Where(p => p.LabClientId == labClientId);
        if (from is not null)
            query = query.Where(p => p.PaidAt >= from.Value.Date);
        if (to is not null)
            query = query.Where(p => p.PaidAt < to.Value.Date.AddDays(1));

        return await query
            .OrderByDescending(p => p.PaidAt)
            .ThenByDescending(p => p.Id)
            .ToPagedResultAsync(page, pageSize, AccountingMapping.MapPayment, cancellationToken);
    }

    public async Task<LabAccountPaymentDto> CreatePaymentAsync(SaveLabAccountPaymentCommand command, CancellationToken cancellationToken)
    {
        ValidatePayment(command.Amount, command.PaymentMethod);
        var lab = await db.Users.FirstOrDefaultAsync(u => u.Id == command.LabClientId, cancellationToken)
            ?? throw new ApplicationNotFoundException($"Lab client '{command.LabClientId}' was not found.");

        var entity = new LabAccountPayment
        {
            LabClientId = command.LabClientId,
            LabClient = lab,
            Amount = command.Amount,
            PaidAt = command.PaidAt,
            PaymentMethod = command.PaymentMethod.Trim(),
            ReferenceNumber = InputGuard.TrimToNull(command.ReferenceNumber),
            Notes = InputGuard.TrimToNull(command.Notes)
        };

        await accessPolicyEvaluator.RequireAccessAsync(entity, "lab_account_payments", "create", "accounting resource", cancellationToken);
        db.LabAccountPayments.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return AccountingMapping.MapPayment(entity);
    }

    public async Task<LabAccountPaymentDto> UpdatePaymentAsync(int id, SaveLabAccountPaymentCommand command, CancellationToken cancellationToken)
    {
        ValidatePayment(command.Amount, command.PaymentMethod);
        var entity = await db.LabAccountPayments.Include(p => p.LabClient)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken)
            ?? throw new ApplicationNotFoundException($"Payment '{id}' was not found.");
        await accessPolicyEvaluator.RequireAccessAsync(entity, "lab_account_payments", "update", "accounting resource", cancellationToken);
        var lab = await db.Users.FirstOrDefaultAsync(u => u.Id == command.LabClientId, cancellationToken)
            ?? throw new ApplicationNotFoundException($"Lab client '{command.LabClientId}' was not found.");

        entity.LabClientId = command.LabClientId;
        entity.LabClient = lab;
        entity.Amount = command.Amount;
        entity.PaidAt = command.PaidAt;
        entity.PaymentMethod = command.PaymentMethod.Trim();
        entity.ReferenceNumber = InputGuard.TrimToNull(command.ReferenceNumber);
        entity.Notes = InputGuard.TrimToNull(command.Notes);

        await db.SaveChangesAsync(cancellationToken);
        return AccountingMapping.MapPayment(entity);
    }

    public async Task DeletePaymentAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await db.LabAccountPayments.FirstOrDefaultAsync(p => p.Id == id, cancellationToken)
            ?? throw new ApplicationNotFoundException($"Payment '{id}' was not found.");
        await accessPolicyEvaluator.RequireAccessAsync(entity, "lab_account_payments", "delete", "accounting resource", cancellationToken);
        db.LabAccountPayments.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
    }

    private static void ValidatePayment(decimal amount, string paymentMethod)
    {
        if (amount <= 0)
            throw new ApplicationBadRequestException("Payment amount must be greater than zero.");
        if (string.IsNullOrWhiteSpace(paymentMethod))
            throw new ApplicationBadRequestException("Payment method is required.");
    }
}
