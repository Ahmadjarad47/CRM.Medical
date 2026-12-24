using CRM.Medical.Domain.Entities;

namespace CRM.Medical.Application.Authorization;

public interface IAccessPolicyRuleStore
{
    Task<IReadOnlyList<AccessPolicy>> GetEnabledPoliciesAsync(string resource, string action, CancellationToken cancellationToken);

    /// <summary>Drops the cached rules; call after any policy change.</summary>
    void Invalidate();
}
