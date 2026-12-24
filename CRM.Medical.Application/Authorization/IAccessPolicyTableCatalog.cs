namespace CRM.Medical.Application.Authorization;

/// <summary>Describes the database tables and columns a policy condition can refer to.</summary>
public interface IAccessPolicyTableCatalog
{
    IReadOnlyList<AccessPolicyTableMetadataResponse> ListTables();
}
