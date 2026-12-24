using System.Linq.Expressions;
using CRM.Medical.Application.Authorization;
using CRM.Medical.Domain.Entities;

namespace CRM.Medical.Infrastructure.Authorization;

internal sealed class AccessPolicyEvaluator(
    ICurrentSubjectAccessor subjectAccessor,
    IAccessPolicyRuleStore ruleStore,
    IAccessPolicyConditionParser parser,
    IAccessPolicyConditionValidator validator,
    IAccessPolicyExpressionCompiler compiler) : IAccessPolicyEvaluator
{
    public async Task<IQueryable<TEntity>> ApplyAsync<TEntity>(
        IQueryable<TEntity> query,
        string resource,
        string action,
        CancellationToken cancellationToken)
    {
        var subject = await subjectAccessor.GetCurrentAsync(cancellationToken);
        var policies = await ruleStore.GetEnabledPoliciesAsync(resource, action, cancellationToken);
        var applicable = FilterApplicable(policies, subject);
        if (applicable.Count == 0)
            return query.Where(_ => false);

        var allows = new List<Expression<Func<TEntity, bool>>>();
        var denies = new List<Expression<Func<TEntity, bool>>>();

        foreach (var policy in applicable)
        {
            var condition = parser.Parse(policy.Condition);
            var validation = validator.Validate<TEntity>(condition);
            if (!validation.IsValid)
            {
                // A broken allow rule grants nothing; a broken deny rule must not silently stop denying.
                if (policy.Effect == AccessPolicyEffect.Deny)
                    return query.Where(_ => false);
                continue;
            }

            var expression = compiler.Compile<TEntity>(condition, subject);
            if (policy.Effect == AccessPolicyEffect.Deny)
                denies.Add(expression);
            else
                allows.Add(expression);
        }

        if (allows.Count == 0)
            return query.Where(_ => false);

        var allowPredicate = allows.Aggregate((current, next) => current.Or(next));
        query = query.Where(allowPredicate);
        if (denies.Count > 0)
        {
            var denyPredicate = denies.Aggregate((current, next) => current.Or(next));
            query = query.Where(denyPredicate.Not());
        }

        return query;
    }

    public async Task<bool> CanAccessAsync<TEntity>(
        TEntity entity,
        string resource,
        string action,
        CancellationToken cancellationToken)
    {
        var result = await ApplyAsync(new[] { entity }.AsQueryable(), resource, action, cancellationToken);
        return result.Any();
    }

    private static List<AccessPolicy> FilterApplicable(IReadOnlyList<AccessPolicy> policies, CurrentSubjectContext subject)
    {
        var list = new List<AccessPolicy>();
        foreach (var policy in policies.OrderBy(x => x.Priority))
        {
            if (!subject.IsAuthenticated && policy.SubjectType == AccessPolicySubjectType.Authenticated)
                continue;

            var include = policy.SubjectType switch
            {
                AccessPolicySubjectType.All => true,
                AccessPolicySubjectType.Authenticated => subject.IsAuthenticated,
                AccessPolicySubjectType.User => subject.UserId is not null && string.Equals(policy.SubjectKey, subject.UserId, StringComparison.Ordinal),
                AccessPolicySubjectType.Role => subject.RoleNames.Any(x => string.Equals(x, policy.SubjectKey, StringComparison.OrdinalIgnoreCase)),
                _ => false
            };

            if (include)
                list.Add(policy);
        }
        return list;
    }
}
