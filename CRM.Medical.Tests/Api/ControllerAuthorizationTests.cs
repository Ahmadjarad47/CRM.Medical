using System.Reflection;
using CRM.Medical.API.Controllers.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;

namespace CRM.Medical.Tests.Api;

/// <summary>Every endpoint must say who may call it, so a new controller cannot be left open by accident.</summary>
public sealed class ControllerAuthorizationTests
{
    private static readonly Type[] Controllers = typeof(AdminBaseController).Assembly.GetTypes()
        .Where(type => !type.IsAbstract && typeof(ControllerBase).IsAssignableFrom(type))
        .ToArray();

    [Fact]
    public void Every_endpoint_requires_login_or_is_marked_public()
    {
        var undecided =
            from controller in Controllers
            from action in controller.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            where action.GetCustomAttributes<HttpMethodAttribute>().Any()
            where !IsDecided(controller) && !IsDecided(action)
            select $"{controller.Name}.{action.Name}";

        Assert.Empty(undecided);
    }

    [Fact]
    public void Admin_endpoints_require_the_admin_role()
    {
        var open = Controllers
            .Where(type => type.GetCustomAttributes<RouteAttribute>()
                .Any(route => route.Template.StartsWith("api/admin", StringComparison.OrdinalIgnoreCase)))
            .Where(type => !type.GetCustomAttributes<AuthorizeAttribute>().Any(a => a.Roles == "Admin"))
            .Select(type => type.Name);

        Assert.Empty(open);
    }

    private static bool IsDecided(MemberInfo member) =>
        member.GetCustomAttributes().Any(a => a is IAuthorizeData or IAllowAnonymous);
}
