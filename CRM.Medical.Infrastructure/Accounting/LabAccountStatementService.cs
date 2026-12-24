using CRM.Medical.Application.Authorization;
using CRM.Medical.Application.Common.Storage;
using CRM.Medical.Application.Exceptions;
using CRM.Medical.Application.Features.Accounting.CQRS;
using CRM.Medical.Application.Features.Accounting.DTOs;
using CRM.Medical.Application.Features.Accounting.Services;
using CRM.Medical.Domain.Entities;
using CRM.Medical.Domain.Entities.Accounting;
using CRM.Medical.Infrastructure.Common;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.Accounting;

public sealed class LabAccountStatementService(
    MedicalDbContext db,
    IFileStorageService fileStorage,
    IAccessPolicyEvaluator accessPolicyEvaluator,
    AccountingSettingsProvider settingsProvider) : ILabAccountStatementService
{
    public async Task<LabAccountStatementDto> GetStatementAsync(
        string labClientId,
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken)
    {
        var period = StatementPeriod.Create(from, to);
        var settings = await settingsProvider.GetOrCreateSettingsAsync(cancellationToken);
        var lab = await FindLabAsync(labClientId, cancellationToken);

        // Everything below, balances included, only counts rows the caller's policies allow.
        var visibleRequests = await accessPolicyEvaluator.ApplyAsync(
            db.TestRequests.AsNoTracking().Where(r => r.LabClientId == labClientId),
            "test_requests", "read", cancellationToken);
        var visiblePayments = await accessPolicyEvaluator.ApplyAsync(
            db.LabAccountPayments.AsNoTracking().Where(p => p.LabClientId == labClientId),
            "lab_account_payments", "read", cancellationToken);

        var requests = await visibleRequests
            .Include(r => r.MedicalTest)
            .Include(r => r.ExternalPatient)
            .Where(r => r.RequestDate >= period.FromInclusive && r.RequestDate < period.ToExclusive)
            .OrderBy(r => r.RequestDate).ThenBy(r => r.Id)
            .ToListAsync(cancellationToken);
        var payments = await visiblePayments
            .Where(p => p.PaidAt >= period.FromInclusive && p.PaidAt < period.ToExclusive)
            .OrderBy(p => p.PaidAt).ThenBy(p => p.Id)
            .ToListAsync(cancellationToken);

        var patientNames = await GetPatientNamesAsync(requests, cancellationToken);
        var rows = LabAccountStatementCalculator.BuildRows(requests, payments, patientNames);
        var balanceBefore = await GetBalanceBeforeAsync(
            visibleRequests, visiblePayments, period.FromInclusive, cancellationToken);
        var balanceUntilEnd = await GetBalanceBeforeAsync(
            visibleRequests, visiblePayments, period.ToExclusive, cancellationToken);

        return new LabAccountStatementDto(
            AccountingMapping.MapSettings(settings),
            labClientId,
            lab.FullName,
            period.FromInclusive,
            period.ToInclusive,
            balanceUntilEnd,
            rows,
            LabAccountStatementCalculator.BuildTotals(rows, payments, balanceBefore, balanceUntilEnd),
            LabAccountStatementCalculator.BuildChart(rows, payments, period.FromInclusive, period.ToInclusive),
            LabAccountStatementCalculator.BuildAnalysis(rows),
            await ListFilesAsync(labClientId, period, cancellationToken));
    }

    public async Task<byte[]> GenerateStatementPdfAsync(
        string labClientId,
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken) =>
        LabAccountStatementPdf.Render(await GetStatementAsync(labClientId, from, to, cancellationToken));

    public async Task<LabAccountStatementFileDto> UploadStatementPdfAsync(
        UploadLabAccountStatementPdfCommand command,
        CancellationToken cancellationToken)
    {
        if (command.File is null)
            throw new ApplicationBadRequestException("PDF file is required.");

        var period = StatementPeriod.Create(command.From, command.To);
        var entity = new LabAccountStatementFile
        {
            LabClientId = command.LabClientId,
            LabClient = await FindLabAsync(command.LabClientId, cancellationToken),
            PeriodFrom = period.FromInclusive,
            PeriodTo = period.ToInclusive,
            OriginalFileName = command.File.FileName,
            Notes = InputGuard.TrimToNull(command.Notes)
        };

        await accessPolicyEvaluator.RequireAccessAsync(
            entity, "lab_account_statement_files", "create", "accounting resource", cancellationToken);

        entity.FileUrl = await fileStorage.UploadPdfAsync(command.File, cancellationToken);
        db.LabAccountStatementFiles.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return AccountingMapping.MapStatementFile(entity);
    }

    private async Task<User> FindLabAsync(string labClientId, CancellationToken cancellationToken) =>
        await db.Users.FirstOrDefaultAsync(u => u.Id == labClientId, cancellationToken)
        ?? throw new ApplicationNotFoundException($"Lab client '{labClientId}' was not found.");

    private async Task<IReadOnlyDictionary<string, string>> GetPatientNamesAsync(
        List<TestRequest> requests,
        CancellationToken cancellationToken)
    {
        var ids = requests.Select(r => r.DirectPatientId).Where(id => id is not null).Distinct().ToArray();
        return await db.Users.AsNoTracking()
            .Where(u => ids.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.FullName, cancellationToken);
    }

    private async Task<IReadOnlyList<LabAccountStatementFileDto>> ListFilesAsync(
        string labClientId, StatementPeriod period, CancellationToken cancellationToken)
    {
        var visibleFiles = await accessPolicyEvaluator.ApplyAsync(
            db.LabAccountStatementFiles.AsNoTracking().Include(f => f.LabClient),
            "lab_account_statement_files", "read", cancellationToken);
        var files = await visibleFiles
            .Where(f => f.LabClientId == labClientId
                && f.PeriodFrom == period.FromInclusive && f.PeriodTo == period.ToInclusive)
            .OrderByDescending(f => f.CreatedAt)
            .ToListAsync(cancellationToken);
        return files.Select(AccountingMapping.MapStatementFile).ToList();
    }

    private static async Task<decimal> GetBalanceBeforeAsync(
        IQueryable<TestRequest> requests, IQueryable<LabAccountPayment> payments,
        DateTime exclusiveDate, CancellationToken cancellationToken)
    {
        var billed = await requests.Where(r => r.RequestDate < exclusiveDate).SumAsync(r => r.TotalAmount, cancellationToken);
        var paid = await payments.Where(p => p.PaidAt < exclusiveDate).SumAsync(p => p.Amount, cancellationToken);
        return Convert.ToDecimal(billed) - paid;
    }
}
