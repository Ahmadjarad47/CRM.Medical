using System.Linq.Expressions;
using CRM.Medical.Application.Common.Queries;
using CRM.Medical.Domain.Entities;
using CRM.Medical.Infrastructure.Common;
using CRM.Medical.Infrastructure.Persistence;

namespace CRM.Medical.Infrastructure.MedicalWorkflow;

/// <summary>Which request fields the search box can match, by name ("doctor:...") or by default.</summary>
internal static class TestRequestSearch
{
    public static IQueryable<TestRequest> ApplyTestRequestSearch(
        this IQueryable<TestRequest> query,
        string? search,
        MedicalDbContext db)
    {
        var fields = BuildTextFields(db);
        return query.ApplyAdvancedSearch(search, fields, ExactFields, MatchAnyId, [.. fields.Values]);
    }

    private static readonly IReadOnlyDictionary<string, Func<string, Expression<Func<TestRequest, bool>>?>> ExactFields =
        new Dictionary<string, Func<string, Expression<Func<TestRequest, bool>>?>>(StringComparer.OrdinalIgnoreCase)
        {
            ["id"] = token => SearchPredicates.WhenInt<TestRequest>(token, value => r => r.Id == value),
            ["medicaltestid"] = token => SearchPredicates.WhenInt<TestRequest>(token, value => r => r.MedicalTestId == value),
            ["externalpatientid"] = token => SearchPredicates.WhenInt<TestRequest>(token, value => r => r.ExternalPatientId == value)
        };

    private static Expression<Func<TestRequest, bool>>? MatchAnyId(string token) =>
        SearchPredicates.WhenInt<TestRequest>(token, value => r =>
            r.Id == value ||
            r.MedicalTestId == value ||
            r.ExternalPatientId == value);

    private static Dictionary<string, Expression<Func<TestRequest, string?>>> BuildTextFields(MedicalDbContext db) =>
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["status"] = r => r.Status,
            ["notes"] = r => r.Notes,
            ["doctor"] = r => r.DoctorId,
            ["lab"] = r => r.LabClientId,
            ["directpatient"] = r => r.DirectPatientId,
            ["medicaltestnamear"] = r => r.MedicalTest.NameAr,
            ["medicaltestnameen"] = r => r.MedicalTest.NameEn,
            ["externalpatientname"] = r => r.ExternalPatient == null ? null : r.ExternalPatient.FullName,
            ["doctorname"] = r => db.Users.Where(u => u.Id == r.DoctorId).Select(u => u.FullName).FirstOrDefault(),
            ["labname"] = r => db.Users.Where(u => u.Id == r.LabClientId).Select(u => u.FullName).FirstOrDefault(),
            ["patientname"] = r => db.Users.Where(u => u.Id == r.DirectPatientId).Select(u => u.FullName).FirstOrDefault()
        };
}
