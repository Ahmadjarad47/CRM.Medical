namespace CRM.Medical.Application.Authorization;

public sealed record CurrentSubjectContext(
    string? UserId,
    IReadOnlyList<string> RoleNames,
    IReadOnlyList<string> RoleIds,
    string? City,
    string? CreatedByUserId,
    bool IsAuthenticated,
    string? Email = null,
    string? TenantId = null);
