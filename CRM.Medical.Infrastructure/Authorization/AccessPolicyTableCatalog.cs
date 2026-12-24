using CRM.Medical.Application.Authorization;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace CRM.Medical.Infrastructure.Authorization;

internal sealed class AccessPolicyTableCatalog(MedicalDbContext db) : IAccessPolicyTableCatalog
{
    public IReadOnlyList<AccessPolicyTableMetadataResponse> ListTables() =>
        db.Model.GetEntityTypes()
            .Select(Describe)
            .OfType<AccessPolicyTableMetadataResponse>()
            .OrderBy(table => table.TableName)
            .ToList();

    private static AccessPolicyTableMetadataResponse? Describe(IEntityType entityType)
    {
        var tableName = entityType.GetTableName();
        if (string.IsNullOrWhiteSpace(tableName))
            return null;

        var schema = entityType.GetSchema();
        var storeObject = StoreObjectIdentifier.Table(tableName, schema);
        var columns = entityType.GetProperties()
            .Select(property => new AccessPolicyColumnMetadataResponse(
                property.Name,
                property.GetColumnName(storeObject) ?? property.Name,
                property.ClrType.Name,
                property.IsNullable))
            .OrderBy(column => column.ColumnName)
            .ToList();

        return new AccessPolicyTableMetadataResponse(tableName, schema, entityType.ClrType.Name, columns);
    }
}
