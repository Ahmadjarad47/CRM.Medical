using CRM.Medical.Application.Exceptions;

namespace CRM.Medical.Infrastructure.Accounting;

/// <summary>Whole-day statement period; both days are included.</summary>
internal sealed record StatementPeriod(DateTime FromInclusive, DateTime ToInclusive, DateTime ToExclusive)
{
    public static StatementPeriod Create(DateTime from, DateTime to)
    {
        var start = from.Date;
        var end = to.Date;
        return end < start
            ? throw new ApplicationBadRequestException("The end date must be greater than or equal to the start date.")
            : new StatementPeriod(start, end, end.AddDays(1));
    }
}
