using System.Globalization;
using CRM.Medical.Application.Features.Accounting.DTOs;
using CRM.Medical.Domain.Entities;
using CRM.Medical.Domain.Entities.Accounting;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.Accounting;

/// <summary>Pure calculations behind the lab account statement: rows, chart and analysis.</summary>
internal static class LabAccountStatementCalculator
{
    /// <summary>One row per request; the period's payments are applied to the oldest rows first.</summary>
    public static IReadOnlyList<LabAccountStatementRowDto> BuildRows(
        IReadOnlyList<TestRequest> requests,
        IReadOnlyList<LabAccountPayment> payments,
        IReadOnlyDictionary<string, string> directPatientNames)
    {
        var remainingPayments = payments.Sum(p => p.Amount);
        var rows = new List<LabAccountStatementRowDto>(requests.Count);
        foreach (var request in requests)
        {
            var price = Convert.ToDecimal(request.TotalAmount);
            if (price <= 0)
                price = Convert.ToDecimal(request.MedicalTest.Price);

            var appliedPayment = Math.Min(price, remainingPayments);
            remainingPayments -= appliedPayment;
            rows.Add(new LabAccountStatementRowDto(
                request.RequestDate,
                request.Id,
                ResolvePatientName(request.DirectPatientId, request.ExternalPatient?.FullName, directPatientNames),
                request.MedicalTest.NameAr,
                request.MedicalTest.NameEn,
                price,
                appliedPayment));
        }

        return rows;
    }

    public static LabAccountStatementTotalsDto BuildTotals(
        IReadOnlyList<LabAccountStatementRowDto> rows,
        IReadOnlyList<LabAccountPayment> payments,
        decimal balanceBefore,
        decimal balanceUntilEnd)
    {
        var billed = rows.Sum(r => r.TestPrice);
        var paid = payments.Sum(p => p.Amount);
        return new LabAccountStatementTotalsDto(billed, paid, billed - paid, balanceBefore, balanceUntilEnd);
    }

    private static string ResolvePatientName(
        string? directPatientId,
        string? externalPatientName,
        IReadOnlyDictionary<string, string> directPatientNames)
    {
        if (!string.IsNullOrWhiteSpace(externalPatientName))
            return externalPatientName;
        if (!string.IsNullOrWhiteSpace(directPatientId) && directPatientNames.TryGetValue(directPatientId, out var name))
            return name;
        return "Unknown patient";
    }

    public static IReadOnlyList<AccountingChartPointDto> BuildChart(
        IReadOnlyList<LabAccountStatementRowDto> rows,
        IReadOnlyList<LabAccountPayment> payments,
        DateTime from,
        DateTime to)
    {
        var daySpan = (to.Date - from.Date).TotalDays;
        if (daySpan <= 45)
        {
            return Enumerable.Range(0, (int)daySpan + 1)
                .Select(offset => from.Date.AddDays(offset))
                .Select(day =>
                {
                    var tests = rows.Where(r => r.RequestDate.Date == day).Sum(r => r.TestPrice);
                    var paid = payments.Where(p => p.PaidAt.Date == day).Sum(p => p.Amount);
                    return new AccountingChartPointDto(day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), tests, paid, tests - paid);
                })
                .ToList();
        }

        var months = new List<DateTime>();
        for (var cursor = new DateTime(from.Year, from.Month, 1); cursor <= to; cursor = cursor.AddMonths(1))
            months.Add(cursor);

        return months.Select(month =>
        {
            var tests = rows.Where(r => r.RequestDate.Year == month.Year && r.RequestDate.Month == month.Month).Sum(r => r.TestPrice);
            var paid = payments.Where(p => p.PaidAt.Year == month.Year && p.PaidAt.Month == month.Month).Sum(p => p.Amount);
            return new AccountingChartPointDto(month.ToString("yyyy-MM", CultureInfo.InvariantCulture), tests, paid, tests - paid);
        }).ToList();
    }

    public static AccountingAnalysisDto BuildAnalysis(IReadOnlyList<LabAccountStatementRowDto> rows)
    {
        var total = rows.Sum(r => r.TestPrice);
        var paid = rows.Sum(r => r.PaymentsApplied);
        var top = rows
            .GroupBy(r => r.TestNameEn)
            .Select(g => new { Name = g.Key, Amount = g.Sum(r => r.TestPrice) })
            .OrderByDescending(x => x.Amount)
            .FirstOrDefault();

        return new AccountingAnalysisDto(
            rows.Count,
            rows.Select(r => r.PatientName).Distinct(StringComparer.OrdinalIgnoreCase).Count(),
            rows.Count == 0 ? 0 : total / rows.Count,
            total == 0 ? 0 : Math.Round(paid / total * 100, 2),
            top?.Name ?? string.Empty,
            top?.Amount ?? 0);
    }
}
