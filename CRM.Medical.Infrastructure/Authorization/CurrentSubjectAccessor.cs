using CRM.Medical.Application.Abstractions;
using CRM.Medical.Application.Authorization;
using CRM.Medical.Domain.Entities;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.Authorization;

internal sealed class CurrentSubjectAccessor(
    ICurrentUserAccessor currentUser,
    MedicalDbContext db,
    UserManager<User> userManager) : ICurrentSubjectAccessor
{
    public async Task<CurrentSubjectContext> GetCurrentAsync(CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return new CurrentSubjectContext(null, [], [], null, null, false);

        var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == userId, cancellationToken);
        var roles = currentUser.Roles.Count > 0
            ? currentUser.Roles
            : (await userManager.GetRolesAsync(new User { Id = userId })).ToArray();

        var roleIds = await (
            from ur in db.UserRoles.AsNoTracking()
            where ur.UserId == userId
            select ur.RoleId).ToListAsync(cancellationToken);

        return new CurrentSubjectContext(
            userId,
            roles,
            roleIds,
            user?.City,
            user?.CreatedByUserId,
            true,
            currentUser.Email ?? user?.Email,
            currentUser.TenantId);
    }
}
