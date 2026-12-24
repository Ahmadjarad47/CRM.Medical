using CRM.Medical.Application.Authorization;
using CRM.Medical.Application.Exceptions;

namespace CRM.Medical.Infrastructure.Common;

internal static class AccessPolicyEvaluatorExtensions
{
    /// <summary>Throws 403 "You cannot {action} this {label}." when the policies do not allow the action.</summary>
    public static async Task RequireAccessAsync<TEntity>(
        this IAccessPolicyEvaluator evaluator,
        TEntity entity,
        string resource,
        string action,
        string label,
        CancellationToken cancellationToken)
    {
        if (!await evaluator.CanAccessAsync(entity, resource, action, cancellationToken))
            throw new ApplicationForbiddenException($"You cannot {action} this {label}.");
    }
}
