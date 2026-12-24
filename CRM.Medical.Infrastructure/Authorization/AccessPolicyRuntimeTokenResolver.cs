using CRM.Medical.Application.Authorization;

namespace CRM.Medical.Infrastructure.Authorization;

internal sealed class AccessPolicyRuntimeTokenResolver : IAccessPolicyRuntimeTokenResolver
{
    public object? Resolve(string token, CurrentSubjectContext subject) =>
        token switch
        {
            "@CurrentUserId" => subject.UserId,
            "@CurrentUserEmail" => subject.Email,
            "@CurrentUserRole" => subject.RoleNames.FirstOrDefault(),
            "@CurrentRoleIds" => subject.RoleIds,
            "@CurrentRoleNames" => subject.RoleNames,
            "@CurrentTenantId" => subject.TenantId,
            "@CurrentCity" => subject.City,
            "@CurrentUserCreatedById" => subject.CreatedByUserId,
            "@NowUtc" => DateTime.UtcNow,
            _ => null
        };
}
