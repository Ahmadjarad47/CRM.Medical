namespace CRM.Medical.Application.Authorization;

public sealed record AccessPolicyColumnMetadataResponse(
    string FieldName,
    string ColumnName,
    string Type,
    bool IsNullable);
