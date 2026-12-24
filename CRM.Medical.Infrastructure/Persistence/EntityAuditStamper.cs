using CRM.Medical.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace CRM.Medical.Infrastructure.Persistence;

/// <summary>Fills created/updated times and the creator just before changes are saved.</summary>
internal static class EntityAuditStamper
{
    public static void Apply(ChangeTracker changeTracker, DateTime utcNow, string? currentUserId)
    {
        foreach (var entry in changeTracker.Entries<User>())
        {
            if (entry.State == EntityState.Added && entry.Entity.CreatedAt == default)
                entry.Entity.CreatedAt = utcNow;
            else if (entry.State == EntityState.Modified)
                entry.Entity.UpdatedAt = utcNow;
        }

        foreach (var entry in changeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                if (entry.Entity.CreatedAt == default)
                    entry.Entity.CreatedAt = utcNow;
                if (string.IsNullOrWhiteSpace(entry.Entity.CreatedByUserId) && !string.IsNullOrWhiteSpace(currentUserId))
                    entry.Entity.CreatedByUserId = currentUserId;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = utcNow;
            }
        }
    }
}
