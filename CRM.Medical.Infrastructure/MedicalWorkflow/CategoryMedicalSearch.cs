using System.Linq.Expressions;
using CRM.Medical.Application.Common.Queries;
using CRM.Medical.Domain.Entities;
using CRM.Medical.Infrastructure.Common;

namespace CRM.Medical.Infrastructure.MedicalWorkflow;

/// <summary>Fields the search box can match, by name ("id:5") or by default.</summary>
internal static class CategoryMedicalSearch
{
    private static readonly IReadOnlyDictionary<string, Expression<Func<CategoryMedical, string?>>> SearchFields =
        new Dictionary<string, Expression<Func<CategoryMedical, string?>>>(StringComparer.OrdinalIgnoreCase)
        {
            ["namear"] = c => c.NameAr,
            ["nameen"] = c => c.NameEn,
            ["description"] = c => c.Description
        };

    private static readonly IReadOnlyDictionary<string, Func<string, Expression<Func<CategoryMedical, bool>>?>> ExactSearchFields =
        new Dictionary<string, Func<string, Expression<Func<CategoryMedical, bool>>?>>(StringComparer.OrdinalIgnoreCase)
        {
            ["id"] = token => SearchPredicates.WhenInt<CategoryMedical>(token, value => c => c.Id == value)
        };

    public static IQueryable<CategoryMedical> ApplyCategoryMedicalSearch(this IQueryable<CategoryMedical> query, string? search) =>
        query.ApplyAdvancedSearch(
            search,
            SearchFields,
            ExactSearchFields,
            BuildDefaultExactPredicate,
            c => c.NameAr,
            c => c.NameEn,
            c => c.Description);

    private static Expression<Func<CategoryMedical, bool>>? BuildDefaultExactPredicate(string token) =>
        SearchPredicates.WhenInt<CategoryMedical>(token, value => c => c.Id == value);
}
