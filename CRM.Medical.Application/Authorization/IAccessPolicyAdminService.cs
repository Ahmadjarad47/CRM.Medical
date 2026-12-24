using CRM.Medical.Domain.Entities;

namespace CRM.Medical.Application.Authorization;

/// <summary>Creates and changes access policies; changes take effect immediately.</summary>
public interface IAccessPolicyAdminService
{
    Task<IReadOnlyList<AccessPolicy>> ListAsync(CancellationToken cancellationToken);
    Task<AccessPolicy> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<AccessPolicy> CreateAsync(AccessPolicy policy, CancellationToken cancellationToken);
    Task<AccessPolicy> UpdateAsync(Guid id, AccessPolicy changes, CancellationToken cancellationToken);
    Task SetEnabledAsync(Guid id, bool isEnabled, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
    AccessPolicyValidationResult Validate(AccessPolicy policy);
}
