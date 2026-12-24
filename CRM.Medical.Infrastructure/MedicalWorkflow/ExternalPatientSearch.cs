using System.Linq.Expressions;
using CRM.Medical.Application.Common.Queries;
using CRM.Medical.Domain.Entities;
using CRM.Medical.Infrastructure.Common;

namespace CRM.Medical.Infrastructure.MedicalWorkflow;

/// <summary>Fields the search box can match, by name ("id:5") or by default.</summary>
internal static class ExternalPatientSearch
{
    private static readonly IReadOnlyDictionary<string, Expression<Func<ExternalPatient, string?>>> SearchFields =
        new Dictionary<string, Expression<Func<ExternalPatient, string?>>>(StringComparer.OrdinalIgnoreCase)
        {
            ["name"] = e => e.FullName,
            ["phone"] = e => e.PhoneNumber,
            ["externalid"] = e => e.ExternalId,
            ["gender"] = e => e.Gender,
            ["linkeddirectpatient"] = e => e.LinkedDirectPatientId
        };

    private static readonly IReadOnlyDictionary<string, Func<string, Expression<Func<ExternalPatient, bool>>?>> ExactSearchFields =
        new Dictionary<string, Func<string, Expression<Func<ExternalPatient, bool>>?>>(StringComparer.OrdinalIgnoreCase)
        {
            ["id"] = token => SearchPredicates.WhenInt<ExternalPatient>(token, value => e => e.Id == value),
            ["age"] = token => SearchPredicates.WhenInt<ExternalPatient>(token, value => e => e.Age == value)
        };

    public static IQueryable<ExternalPatient> ApplyExternalPatientSearch(this IQueryable<ExternalPatient> query, string? search) =>
        query.ApplyAdvancedSearch(
            search,
            SearchFields,
            ExactSearchFields,
            BuildDefaultExactPredicate,
            e => e.FullName,
            e => e.PhoneNumber,
            e => e.ExternalId,
            e => e.Gender,
            e => e.LinkedDirectPatientId);

    private static Expression<Func<ExternalPatient, bool>>? BuildDefaultExactPredicate(string token) =>
        SearchPredicates.WhenInt<ExternalPatient>(token, value => e => e.Id == value || e.Age == value);
}
