using System.Linq.Expressions;
using CRM.Medical.Application.Common.Queries;
using CRM.Medical.Domain.Entities;
using CRM.Medical.Domain.Enums;
using CRM.Medical.Infrastructure.Common;

namespace CRM.Medical.Infrastructure.MedicalWorkflow;

/// <summary>Fields the search box can match, by name ("id:5") or by default.</summary>
internal static class MedicalTestSearch
{
    private static readonly IReadOnlyDictionary<string, Expression<Func<MedicalTest, string?>>> SearchFields =
        new Dictionary<string, Expression<Func<MedicalTest, string?>>>(StringComparer.OrdinalIgnoreCase)
        {
            ["namear"] = t => t.NameAr,
            ["nameen"] = t => t.NameEn,
            ["categorynamear"] = t => t.CategoryMedical.NameAr,
            ["categorynameen"] = t => t.CategoryMedical.NameEn,
            ["sample"] = t => t.SampleType
        };

    private static readonly IReadOnlyDictionary<string, Func<string, Expression<Func<MedicalTest, bool>>?>> ExactSearchFields =
        new Dictionary<string, Func<string, Expression<Func<MedicalTest, bool>>?>>(StringComparer.OrdinalIgnoreCase)
        {
            ["id"] = token => SearchPredicates.WhenInt<MedicalTest>(token, value => t => t.Id == value),
            ["categorymedicalid"] = token => SearchPredicates.WhenInt<MedicalTest>(token, value => t => t.CategoryMedicalId == value),
            ["status"] = ParseStatusPredicate
        };

    public static IQueryable<MedicalTest> ApplyMedicalTestSearch(this IQueryable<MedicalTest> query, string? search) =>
        query.ApplyAdvancedSearch(
            search,
            SearchFields,
            ExactSearchFields,
            BuildDefaultExactPredicate,
            t => t.NameAr,
            t => t.NameEn,
            t => t.CategoryMedical.NameAr,
            t => t.CategoryMedical.NameEn,
            t => t.SampleType);

    private static Expression<Func<MedicalTest, bool>>? BuildDefaultExactPredicate(string token) =>
        SearchPredicates.WhenInt<MedicalTest>(token, value => t => t.Id == value);

    private static Expression<Func<MedicalTest, bool>>? ParseStatusPredicate(string token) =>
        Enum.TryParse<MedicalTestStatus>(token, true, out var status)
            ? t => t.Status == status
            : null;
}
