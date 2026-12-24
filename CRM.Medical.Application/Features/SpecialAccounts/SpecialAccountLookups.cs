using CRM.Medical.Application.Features.SpecialAccounts.DTOs;

namespace CRM.Medical.Application.Features.SpecialAccounts;

/// <summary>Suggested values for the payment and expense forms.</summary>
public static class SpecialAccountLookups
{
    public static readonly IReadOnlyList<LookupItem> PaymentDescriptions =
    [
        new("consultation", "Consultation fees", "أتعاب استشارة"),
        new("lab_share", "Laboratory share", "حصة مختبر"),
        new("equipment", "Equipment rental", "إيجار معدات"),
        new("other_income", "Other income", "دخل آخر")
    ];

    public static readonly IReadOnlyList<LookupItem> ExpenseTypes =
    [
        new("rent", "Rent", "إيجار"),
        new("utilities", "Utilities", "مرافق"),
        new("supplies", "Supplies", "مستلزمات"),
        new("salary", "Salaries", "رواتب"),
        new("other_exp", "Other expense", "مصروف آخر")
    ];
}
