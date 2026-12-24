using System.Text.Json;
using CRM.Medical.Application.Authorization;
using CRM.Medical.Domain.Entities;
using static CRM.Medical.Tests.Authorization.AccessPolicyTestKit;

namespace CRM.Medical.Tests.Authorization;

/// <summary>How allow and deny rules combine.</summary>
public sealed class AccessPolicyEvaluatorTests
{
    [Fact]
    public async Task Evaluator_Should_Apply_Allow_And_Deny()
    {
        var subject = new CurrentSubjectContext("u1", ["Doctor"], [], null, null, true);
        var policies = new List<AccessPolicy>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Resource = "test_requests",
                Action = "read",
                Effect = AccessPolicyEffect.Allow,
                SubjectType = AccessPolicySubjectType.Role,
                SubjectKey = "Doctor",
                Priority = 10,
                IsEnabled = true,
                Condition = JsonDocument.Parse("""{"field":"doctorId","operator":"eq","value":"@CurrentUserId"}""")
            },
            new()
            {
                Id = Guid.NewGuid(),
                Resource = "test_requests",
                Action = "read",
                Effect = AccessPolicyEffect.Deny,
                SubjectType = AccessPolicySubjectType.Role,
                SubjectKey = "Doctor",
                Priority = 1,
                IsEnabled = true,
                Condition = JsonDocument.Parse("""{"field":"status","operator":"eq","value":"Blocked"}""")
            }
        };

        var evaluator = CreateEvaluator(subject, policies);

        var data = new[]
        {
            new TestRequest { Id = 1, DoctorId = "u1", Status = "Open" },
            new TestRequest { Id = 2, DoctorId = "u1", Status = "Blocked" },
            new TestRequest { Id = 3, DoctorId = "u2", Status = "Open" }
        }.AsQueryable();

        var query = await evaluator.ApplyAsync(data, "test_requests", "read", CancellationToken.None);
        var ids = query.Select(x => x.Id).ToArray();

        Assert.Single(ids);
        Assert.Equal(1, ids[0]);
    }

    [Fact]
    public async Task Evaluator_Should_Apply_Wildcard_Deny_Over_Allow()
    {
        var subject = new CurrentSubjectContext("u1", ["Doctor"], [], null, null, true);
        var policies = new List<AccessPolicy>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Resource = "test_requests",
                Action = "read",
                Effect = AccessPolicyEffect.Allow,
                SubjectType = AccessPolicySubjectType.Role,
                SubjectKey = "Doctor",
                Priority = 10,
                IsEnabled = true,
                Condition = null
            },
            new()
            {
                Id = Guid.NewGuid(),
                Resource = "*",
                Action = "*",
                Effect = AccessPolicyEffect.Deny,
                SubjectType = AccessPolicySubjectType.Role,
                SubjectKey = "Doctor",
                Priority = 1,
                IsEnabled = true,
                Condition = null
            }
        };

        var evaluator = CreateEvaluator(subject, policies);
        var data = new[] { new TestRequest { Id = 1, DoctorId = "u1", Status = "Open" } }.AsQueryable();

        var query = await evaluator.ApplyAsync(data, "test_requests", "read", CancellationToken.None);
        var ids = query.Select(x => x.Id).ToArray();

        Assert.Empty(ids);
    }

    [Fact]
    public async Task Evaluator_Should_Prefer_Exact_Rule_When_Priority_Is_Equal()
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
                Priority = 5,
                IsEnabled = true,
                Condition = JsonDocument.Parse("""{"field":"status","operator":"eq","value":"Open"}""")
            },
            new()
            {
                Id = Guid.NewGuid(),
                Resource = "test_requests",
                Action = "read",
                Effect = AccessPolicyEffect.Allow,
                SubjectType = AccessPolicySubjectType.Role,
                SubjectKey = "Doctor",
                Priority = 5,
                IsEnabled = true,
                Condition = JsonDocument.Parse("""{"field":"doctorId","operator":"eq","value":"@CurrentUserId"}""")
            }
        };

        var evaluator = CreateEvaluator(subject, policies);
        var data = new[]
        {
            new TestRequest { Id = 1, DoctorId = "u1", Status = "Closed" },
            new TestRequest { Id = 2, DoctorId = "u2", Status = "Open" }
        }.AsQueryable();

        var query = await evaluator.ApplyAsync(data, "test_requests", "read", CancellationToken.None);
        var ids = query.Select(x => x.Id).OrderBy(x => x).ToArray();

        Assert.Equal([1, 2], ids);
    }
}
