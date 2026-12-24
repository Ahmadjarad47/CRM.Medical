using System.Reflection;
using CRM.Medical.Application.Authorization;
using CRM.Medical.Domain.Entities;

namespace CRM.Medical.Infrastructure.Authorization;

internal sealed class AccessPolicyConditionValidator : IAccessPolicyConditionValidator
{
    private static readonly HashSet<string> AllowedOperators =
    [
        "eq", "neq", "gt", "gte", "lt", "lte", "in", "nin",
        "contains", "startswith", "endswith", "isnull", "notnull"
    ];
    private static readonly Dictionary<Type, HashSet<string>> RestrictedFieldsByType = new()
    {
        [typeof(User)] = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "id",
            "email",
            "fullName",
            "city",
            "phoneNumber",
            "isActive",
            "emailConfirmed",
            "createdAt",
            "createdByUserId"
        }
    };

    public AccessPolicyValidationResult Validate<TEntity>(AccessConditionNode? condition) =>
        Validate(typeof(TEntity), condition);

    public AccessPolicyValidationResult Validate(Type entityType, AccessConditionNode? condition)
    {
        var result = new AccessPolicyValidationResult();
        ValidateNode(entityType, condition, result, string.Empty);
        return result;
    }

    private static void ValidateNode(Type rootType, AccessConditionNode? node, AccessPolicyValidationResult result, string path)
    {
        if (node is null)
            return;

        switch (node)
        {
            case AccessConditionGroup group:
                foreach (var item in group.All)
                    ValidateNode(rootType, item, result, path);
                foreach (var item in group.Any)
                    ValidateNode(rootType, item, result, path);
                break;
            case AccessConditionCollectionAny collectionAny:
                if (!IsFieldAllowed(rootType, collectionAny.Path))
                {
                    result.Errors.Add($"Field path '{collectionAny.Path}' is not allowed for resource type '{rootType.Name}'.");
                    break;
                }
                var collectionProperty = ResolveProperty(rootType, collectionAny.Path);
                if (collectionProperty is null)
                {
                    result.Errors.Add($"Unknown collection path '{collectionAny.Path}'.");
                    break;
                }
                ValidateNode(collectionProperty.PropertyType.GetGenericArguments().FirstOrDefault() ?? collectionProperty.PropertyType, collectionAny.Condition, result, collectionAny.Path);
                break;
            case AccessConditionPredicate predicate:
                if (!AllowedOperators.Contains(predicate.Operator.ToLowerInvariant()))
                    result.Errors.Add($"Operator '{predicate.Operator}' is not allowed.");
                if (!IsFieldAllowed(rootType, predicate.Field))
                    result.Errors.Add($"Field path '{predicate.Field}' is not allowed for resource type '{rootType.Name}'.");
                if (ResolveProperty(rootType, predicate.Field) is null)
                    result.Errors.Add($"Unknown field path '{predicate.Field}'.");
                break;
        }
    }

    private static bool IsFieldAllowed(Type rootType, string path)
    {
        if (!RestrictedFieldsByType.TryGetValue(rootType, out var allowedFields))
            return true;

        var firstSegment = path.Split('.', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
        return firstSegment is not null && allowedFields.Contains(firstSegment);
    }

    private static PropertyInfo? ResolveProperty(Type type, string path)
    {
        var current = type;
        PropertyInfo? property = null;
        foreach (var segment in path.Split('.', StringSplitOptions.RemoveEmptyEntries))
        {
            property = current.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .FirstOrDefault(p => string.Equals(p.Name, segment, StringComparison.OrdinalIgnoreCase));
            if (property is null)
                return null;
            current = property.PropertyType;
            if (current != typeof(string) && typeof(System.Collections.IEnumerable).IsAssignableFrom(current) && current.IsGenericType)
                current = current.GetGenericArguments()[0];
        }
        return property;
    }
}
