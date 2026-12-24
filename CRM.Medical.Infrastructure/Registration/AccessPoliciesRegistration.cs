using CRM.Medical.Application.Authorization;
using CRM.Medical.Infrastructure.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace CRM.Medical.Infrastructure.Registration;

/// <summary>Database-driven access policies.</summary>
internal static class AccessPoliciesRegistration
{
    public static IServiceCollection AddAccessPolicies(this IServiceCollection services)
    {
        services.AddScoped<ICurrentSubjectAccessor, CurrentSubjectAccessor>();
        services.AddScoped<IAccessPolicyRuleStore, AccessPolicyRuleStore>();
        services.AddScoped<IAccessPolicyConditionParser, AccessPolicyConditionParser>();
        services.AddScoped<IAccessPolicyConditionValidator, AccessPolicyConditionValidator>();
        services.AddScoped<IAccessPolicyMetadataProvider, AccessPolicyMetadataProvider>();
        services.AddScoped<IAccessPolicyRuntimeTokenResolver, AccessPolicyRuntimeTokenResolver>();
        services.AddScoped<IAccessPolicyExpressionCompiler, AccessPolicyExpressionCompiler>();
        services.AddScoped<IAccessPolicyEvaluator, AccessPolicyEvaluator>();
        services.AddScoped<IAccessPolicyReadService, AccessPolicyReadService>();
        services.AddScoped<IAccessPolicyAdminService, AccessPolicyAdminService>();
        services.AddScoped<IAccessPolicyTableCatalog, AccessPolicyTableCatalog>();

        return services;
    }
}
