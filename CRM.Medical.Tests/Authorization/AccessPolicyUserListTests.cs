using System.Text.Json;
using CRM.Medical.Application.Authorization;
using CRM.Medical.Domain.Entities;
using static CRM.Medical.Tests.Authorization.AccessPolicyTestKit;

namespace CRM.Medical.Tests.Authorization;

/// <summary>Who may list which users.</summary>
public sealed class AccessPolicyUserListTests
{
    [Fact]
    public async Task Evaluator_Should_Allow_InactiveViewer_To_List_Only_Inactive_Users()
    {
        var subject = new CurrentSubjectContext("viewer-1", ["InactiveViewer"], [], null, null, true);
        var policies = new List<AccessPolicy>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Resource = "users",
                Action = "read",
                Effect = AccessPolicyEffect.Allow,
                SubjectType = AccessPolicySubjectType.Role,
                SubjectKey = "InactiveViewer",
                Priority = 10,
                IsEnabled = true,
                Condition = JsonDocument.Parse("""{"all":[{"field":"isActive","operator":"eq","value":false}]}""")
            }
        };

        var evaluator = CreateEvaluator(subject, policies);
        var data = new[]
        {
            new User { Id = "u1", FullName = "Inactive A", Email = "i1@test.com", IsActive = false },
            new User { Id = "u2", FullName = "Active B", Email = "a1@test.com", IsActive = true },
            new User { Id = "u3", FullName = "Inactive C", Email = "i2@test.com", IsActive = false }
        }.AsQueryable();

        var query = await evaluator.ApplyAsync(data, "users", "read", CancellationToken.None);
        var ids = query.Select(x => x.Id).OrderBy(x => x).ToArray();

        Assert.Equal(["u1", "u3"], ids);
    }

    [Fact]
    public async Task Evaluator_Should_Not_Return_Active_Users_For_InactiveViewer()
    {
        var subject = new CurrentSubjectContext("viewer-1", ["InactiveViewer"], [], null, null, true);
        var policies = new List<AccessPolicy>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Resource = "users",
                Action = "read",
                Effect = AccessPolicyEffect.Allow,
                SubjectType = AccessPolicySubjectType.Role,
                SubjectKey = "InactiveViewer",
                Priority = 10,
                IsEnabled = true,
                Condition = JsonDocument.Parse("""{"field":"isActive","operator":"eq","value":false}""")
            }
        };

        var evaluator = CreateEvaluator(subject, policies);
        var data = new[] { new User { Id = "u-active", FullName = "Active", Email = "a@test.com", IsActive = true } }.AsQueryable();

        var query = await evaluator.ApplyAsync(data, "users", "read", CancellationToken.None);

        Assert.Empty(query);
    }

    [Fact]
    public async Task Evaluator_Should_Allow_Admin_To_List_All_Users_Via_Db_Policy()
    {
        var subject = new CurrentSubjectContext("admin-1", ["Admin"], [], null, null, true);
        var policies = new List<AccessPolicy>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Resource = "users",
                Action = "read",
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
            new User { Id = "u1", FullName = "Active", Email = "a@test.com", IsActive = true },
            new User { Id = "u2", FullName = "Inactive", Email = "i@test.com", IsActive = false }
        }.AsQueryable();

        var query = await evaluator.ApplyAsync(data, "users", "read", CancellationToken.None);
        var ids = query.Select(x => x.Id).OrderBy(x => x).ToArray();

        Assert.Equal(["u1", "u2"], ids);
    }

    [Fact]
    public async Task Evaluator_Should_Allow_Users_Read_For_NonHardcoded_Role_When_Db_Policy_Exists()
    {
        var subject = new CurrentSubjectContext("viewer-1", ["InactiveViewer"], [], null, null, true);
        var policies = new List<AccessPolicy>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Resource = "users",
                Action = "read",
                Effect = AccessPolicyEffect.Allow,
                SubjectType = AccessPolicySubjectType.Role,
                SubjectKey = "InactiveViewer",
                Priority = 10,
                IsEnabled = true,
                Condition = JsonDocument.Parse("""{"field":"isActive","operator":"eq","value":false}""")
            }
        };

        var evaluator = CreateEvaluator(subject, policies);
        var data = new[] { new User { Id = "u1", FullName = "Inactive", Email = "i@test.com", IsActive = false } }.AsQueryable();

        var query = await evaluator.ApplyAsync(data, "users", "read", CancellationToken.None);
        var ids = query.Select(x => x.Id).ToArray();

        Assert.Equal(["u1"], ids);
    }
}
