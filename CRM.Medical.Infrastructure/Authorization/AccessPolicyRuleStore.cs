using CRM.Medical.Application.Authorization;
using CRM.Medical.Domain.Entities;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace CRM.Medical.Infrastructure.Authorization;

internal sealed class AccessPolicyRuleStore(MedicalDbContext db, IMemoryCache cache) : IAccessPolicyRuleStore
{
    private const string Wildcard = "*";
    private const string StampKey = "access-policies:stamp";

    public async Task<IReadOnlyList<AccessPolicy>> GetEnabledPoliciesAsync(string resource, string action, CancellationToken cancellationToken)
    {
        var cacheKey = $"access-policies:{GetStamp()}:{resource}:{action}";
        if (cache.TryGetValue(cacheKey, out IReadOnlyList<AccessPolicy>? cached) && cached is not null)
            return cached;

        var utcNow = DateTime.UtcNow;
        var policies = await db.Set<AccessPolicy>()
            .AsNoTracking()
            .Where(x =>
                x.IsEnabled
                && x.DeletedAt == null
                && (x.Resource == resource || x.Resource == Wildcard)
                && (x.Action == action || x.Action == Wildcard)
                && (x.ValidFrom == null || x.ValidFrom <= utcNow)
                && (x.ValidTo == null || x.ValidTo >= utcNow))
            .OrderBy(x => x.Priority)
            .ThenBy(x => x.Resource == resource ? 0 : 1)
            .ThenBy(x => x.Action == action ? 0 : 1)
            .ThenBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);

        cache.Set(cacheKey, policies, TimeSpan.FromMinutes(2));
        return policies;
    }

    /// <summary>Every key contains the stamp, so replacing it drops all cached rules at once.</summary>
    public void Invalidate() => cache.Set(StampKey, Guid.NewGuid());

    private Guid GetStamp() => cache.GetOrCreate(StampKey, _ => Guid.NewGuid());
}
