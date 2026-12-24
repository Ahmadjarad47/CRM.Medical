using CRM.Medical.Application.Authorization;
using CRM.Medical.Domain.Entities;
using CRM.Medical.Infrastructure.Authorization;

namespace CRM.Medical.Tests.Authorization;

internal static class AccessPolicyTestKit
{
    public static AccessPolicyEvaluator CreateEvaluator(CurrentSubjectContext subject, IReadOnlyList<AccessPolicy> policies)
    {
        return new AccessPolicyEvaluator(
            new FakeCurrentSubjectAccessor(subject),
            new FakeRuleStore(policies),
            new AccessPolicyConditionParser(),
            new AccessPolicyConditionValidator(),
            new AccessPolicyExpressionCompiler(new AccessPolicyRuntimeTokenResolver()));
    }

    private sealed class FakeCurrentSubjectAccessor(CurrentSubjectContext context) : ICurrentSubjectAccessor
    {
        public Task<CurrentSubjectContext> GetCurrentAsync(CancellationToken cancellationToken) => Task.FromResult(context);
    }

    private sealed class FakeRuleStore(IReadOnlyList<AccessPolicy> policies) : IAccessPolicyRuleStore
    {
        public void Invalidate()
        {
        }

        public Task<IReadOnlyList<AccessPolicy>> GetEnabledPoliciesAsync(string resource, string action, CancellationToken cancellationToken)
            => Task.FromResult(
                policies
                    .Where(x =>
                        (x.Resource == resource || x.Resource == "*")
                        && (x.Action == action || x.Action == "*"))
                    .OrderBy(x => x.Priority)
                    .ThenBy(x => x.Resource == resource ? 0 : 1)
                    .ThenBy(x => x.Action == action ? 0 : 1)
                    .ToList() as IReadOnlyList<AccessPolicy>);
    }
}
