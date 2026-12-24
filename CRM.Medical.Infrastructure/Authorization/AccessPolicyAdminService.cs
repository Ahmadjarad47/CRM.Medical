using CRM.Medical.Application.Authorization;
using CRM.Medical.Application.Common.Time;
using CRM.Medical.Application.Exceptions;
using CRM.Medical.Domain.Entities;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.Authorization;

internal sealed class AccessPolicyAdminService(
    MedicalDbContext db,
    IDateTimeProvider clock,
    IAccessPolicyRuleStore ruleStore,
    IAccessPolicyMetadataProvider metadata,
    IAccessPolicyConditionParser parser,
    IAccessPolicyConditionValidator validator) : IAccessPolicyAdminService
{
    private const string Wildcard = "*";

    public async Task<IReadOnlyList<AccessPolicy>> ListAsync(CancellationToken cancellationToken) =>
        await db.AccessPolicies.AsNoTracking()
            .OrderBy(x => x.Resource)
            .ThenBy(x => x.Action)
            .ThenBy(x => x.Priority)
            .ToListAsync(cancellationToken);

    public async Task<AccessPolicy> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        await db.AccessPolicies.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
        ?? throw NotFound(id);

    public async Task<AccessPolicy> CreateAsync(AccessPolicy policy, CancellationToken cancellationToken)
    {
        EnsureValid(policy);
        policy.Id = Guid.NewGuid();
        policy.CreatedAt = clock.UtcNow;

        db.AccessPolicies.Add(policy);
        await SaveAsync(cancellationToken);
        return policy;
    }

    public async Task<AccessPolicy> UpdateAsync(Guid id, AccessPolicy changes, CancellationToken cancellationToken)
    {
        var entity = await FindAsync(id, cancellationToken);
        EnsureValid(changes);

        entity.Resource = changes.Resource;
        entity.Action = changes.Action;
        entity.Effect = changes.Effect;
        entity.SubjectType = changes.SubjectType;
        entity.SubjectKey = changes.SubjectKey;
        entity.Condition = changes.Condition;
        entity.Priority = changes.Priority;
        entity.IsEnabled = changes.IsEnabled;
        entity.Description = changes.Description;
        entity.UpdatedAt = clock.UtcNow;

        await SaveAsync(cancellationToken);
        return entity;
    }

    public async Task SetEnabledAsync(Guid id, bool isEnabled, CancellationToken cancellationToken)
    {
        var entity = await FindAsync(id, cancellationToken);
        entity.IsEnabled = isEnabled;
        entity.UpdatedAt = clock.UtcNow;
        await SaveAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        db.AccessPolicies.Remove(await FindAsync(id, cancellationToken));
        await SaveAsync(cancellationToken);
    }

    public AccessPolicyValidationResult Validate(AccessPolicy policy)
    {
        var condition = parser.Parse(policy.Condition);
        if (policy.Resource == Wildcard)
            return condition is null ? new() : Invalid("Wildcard resource '*' only supports null condition.");

        return metadata.ResolveEntityType(policy.Resource) is { } entityType
            ? validator.Validate(entityType, condition)
            : Invalid($"Unknown resource '{policy.Resource}'.");
    }

    private void EnsureValid(AccessPolicy policy)
    {
        var validation = Validate(policy);
        if (!validation.IsValid)
            throw new ApplicationBadRequestException(string.Join("; ", validation.Errors));
    }

    private async Task SaveAsync(CancellationToken cancellationToken)
    {
        await db.SaveChangesAsync(cancellationToken);
        ruleStore.Invalidate();
    }

    private async Task<AccessPolicy> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await db.AccessPolicies.FirstOrDefaultAsync(x => x.Id == id, cancellationToken) ?? throw NotFound(id);

    private static AccessPolicyValidationResult Invalid(string error) => new() { Errors = { error } };

    private static ApplicationNotFoundException NotFound(Guid id) => new($"Access policy '{id}' was not found.");
}
