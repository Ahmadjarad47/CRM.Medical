using System.Text.Json;
using CRM.Medical.Application.Authorization;
using CRM.Medical.Domain.Entities;
using static CRM.Medical.Tests.Authorization.AccessPolicyTestKit;

namespace CRM.Medical.Tests.Authorization;

/// <summary>Mistakes in a stored rule must never open access.</summary>
public sealed class AccessPolicyFailClosedTests
{
    private static readonly CurrentSubjectContext Doctor = new("u1", ["Doctor"], [], null, null, true);

    private static readonly IQueryable<TestRequest> Requests = new[]
    {
        new TestRequest { Id = 1, DoctorId = "u1", ExternalPatientId = 5, Status = "Open" },
        new TestRequest { Id = 2, DoctorId = "u1", ExternalPatientId = null, Status = "Open" }
    }.AsQueryable();

    [Fact]
    public async Task Broken_deny_rule_blocks_everything()
    {
        var evaluator = CreateEvaluator(Doctor,
        [
            Rule(AccessPolicyEffect.Allow, null),
            Rule(AccessPolicyEffect.Deny, """{"field":"noSuchField","operator":"eq","value":"x"}""")
        ]);

        Assert.Empty(await evaluator.ApplyAsync(Requests, "test_requests", "read", CancellationToken.None));
    }

    [Fact]
    public async Task In_operator_works_on_nullable_columns()
    {
        var evaluator = CreateEvaluator(Doctor,
            [Rule(AccessPolicyEffect.Allow, """{"field":"externalPatientId","operator":"in","value":[5,6]}""")]);

        var visible = await evaluator.ApplyAsync(Requests, "test_requests", "read", CancellationToken.None);

        Assert.Equal(1, Assert.Single(visible).Id);
    }

    private static AccessPolicy Rule(AccessPolicyEffect effect, string? condition) => new()
    {
        Id = Guid.NewGuid(),
        Resource = "test_requests",
        Action = "read",
        Effect = effect,
        SubjectType = AccessPolicySubjectType.Role,
        SubjectKey = "Doctor",
        IsEnabled = true,
        Condition = condition is null ? null : JsonDocument.Parse(condition)
    };
}
