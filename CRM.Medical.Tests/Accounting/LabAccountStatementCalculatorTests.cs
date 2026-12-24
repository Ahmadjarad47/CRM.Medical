using CRM.Medical.Application.Exceptions;
using CRM.Medical.Domain.Entities;
using CRM.Medical.Domain.Entities.Accounting;
using CRM.Medical.Infrastructure.Accounting;

namespace CRM.Medical.Tests.Accounting;

public sealed class LabAccountStatementCalculatorTests
{
    private static readonly Dictionary<string, string> NoNames = [];

    [Fact]
    public void Payments_cover_the_oldest_requests_first()
    {
        var rows = LabAccountStatementCalculator.BuildRows(
            [Request(1, 100), Request(2, 50)], [new LabAccountPayment { Amount = 120 }], NoNames);

        Assert.Equal([100m, 20m], rows.Select(row => row.PaymentsApplied));
    }

    [Fact]
    public void Request_without_an_amount_uses_the_test_price()
    {
        var rows = LabAccountStatementCalculator.BuildRows([Request(1, 0)], [], NoNames);

        Assert.Equal(75m, Assert.Single(rows).TestPrice);
    }

    [Fact]
    public void Period_includes_the_whole_last_day()
    {
        var period = StatementPeriod.Create(new DateTime(2026, 6, 1, 15, 0, 0), new DateTime(2026, 6, 30));

        Assert.Equal(new DateTime(2026, 6, 1), period.FromInclusive);
        Assert.Equal(new DateTime(2026, 7, 1), period.ToExclusive);
    }

    [Fact]
    public void Period_must_not_end_before_it_starts() =>
        Assert.Throws<ApplicationBadRequestException>(() =>
            StatementPeriod.Create(new DateTime(2026, 6, 2), new DateTime(2026, 6, 1)));

    private static TestRequest Request(int id, double amount) => new()
    {
        Id = id,
        TotalAmount = amount,
        MedicalTest = new MedicalTest { NameAr = "سكر", NameEn = "Glucose", Price = 75 }
    };
}
