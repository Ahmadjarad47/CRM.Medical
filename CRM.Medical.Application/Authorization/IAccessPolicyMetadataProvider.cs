namespace CRM.Medical.Application.Authorization;

public interface IAccessPolicyMetadataProvider
{
    string ResolveResource<TEntity>();

    /// <summary>The entity type behind a policy resource, or null when the resource is unknown.</summary>
    Type? ResolveEntityType(string resource);
}
