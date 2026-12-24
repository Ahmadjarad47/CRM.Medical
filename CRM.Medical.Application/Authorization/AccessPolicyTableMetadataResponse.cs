namespace CRM.Medical.Application.Authorization;

public sealed record AccessPolicyTableMetadataResponse(
    string TableName,
    string? Schema,
    string EntityName,
    IReadOnlyList<AccessPolicyColumnMetadataResponse> Columns);
