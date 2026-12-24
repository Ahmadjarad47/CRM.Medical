using System.Text.Json;
using CRM.Medical.Application.Authorization;
using CRM.Medical.Domain.Entities;
using static CRM.Medical.Tests.Authorization.AccessPolicyTestKit;

namespace CRM.Medical.Tests.Authorization;

/// <summary>Rules written with "*" for the resource or the action.</summary>
public sealed class AccessPolicyWildcardTests
{
    [Fact]
    public async Task Evaluator_Should_Grant_Admin_Full_Access_With_Global_Wildcard()
    {
        var subject = new CurrentSubjectContext("admin-1", ["Admin"], [], null, null, true);
        var policies = new List<AccessPolicy>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Resource = "*",
                Action = "*",
                Effect = AccessPolicyEffect.Allow,
                SubjectType = AccessPolicySubjectType.Role,
                SubjectKey = "Admin",
                Priority = 1,
                IsEnabled = true,
                Condition = null
            }
        };

        var evaluator = CreateEvaluator(subject, policies);
        var data = new[]
        {
            new TestRequest { Id = 1, DoctorId = "u1", Status = "Open" },
            new TestRequest { Id = 2, DoctorId = "u2", Status = "Blocked" }
        }.AsQueryable();

        var query = await evaluator.ApplyAsync(data, "any_resource", "any_action", CancellationToken.None);
        var ids = query.Select(x => x.Id).OrderBy(x => x).ToArray();

        Assert.Equal([1, 2], ids);
    }

    [Fact]
    public async Task Evaluator_Should_Match_Wildcard_Resource_With_Exact_Action()
    {
        var subject = new CurrentSubjectContext("u1", ["Doctor"], [], null, null, true);
        var policies = new List<AccessPolicy>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Resource = "*",
                Action = "read",
                Effect = AccessPolicyEffect.Allow,
                SubjectType = AccessPolicySubjectType.Role,
                SubjectKey = "Doctor",
                Priority = 1,
                IsEnabled = true,
                Condition = JsonDocument.Parse("""{"field":"doctorId","operator":"eq","value":"@CurrentUserId"}""")
            }
        };

        var evaluator = CreateEvaluator(subject, policies);
        var data = new[]
        {
            new TestRequest { Id = 1, DoctorId = "u1", Status = "Open" },
            new TestRequest { Id = 2, DoctorId = "u2", Status = "Open" }
        }.AsQueryable();

        var query = await evaluator.ApplyAsync(data, "test_requests", "read", CancellationToken.None);
        var ids = query.Select(x => x.Id).ToArray();

        Assert.Equal([1], ids);
    }

    [Fact]
    public async Task Evaluator_Should_Match_Exact_Resource_With_Wildcard_Action()
    {
        var subject = new CurrentSubjectContext("u1", ["Doctor"], [], null, null, true);
        var policies = new List<AccessPolicy>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Resource = "test_requests",
                Action = "*",
                Effect = AccessPolicyEffect.Allow,
                SubjectType = AccessPolicySubjectType.Role,
                SubjectKey = "Doctor",
                Priority = 1,
                IsEnabled = true,
                Condition = JsonDocument.Parse("""{"field":"doctorId","operator":"eq","value":"@CurrentUserId"}""")
            }
        };

        var evaluator = CreateEvaluator(subject, policies);
        var data = new[]
        {
            new TestRequest { Id = 1, DoctorId = "u1", Status = "Open" },
            new TestRequest { Id = 2, DoctorId = "u2", Status = "Open" }
        }.AsQueryable();

        var query = await evaluator.ApplyAsync(data, "test_requests", "update", CancellationToken.None);
        var ids = query.Select(x => x.Id).ToArray();

        Assert.Equal([1], ids);
    }
}
