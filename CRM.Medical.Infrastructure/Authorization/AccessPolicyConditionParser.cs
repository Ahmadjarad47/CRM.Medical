using System.Text.Json;
using CRM.Medical.Application.Authorization;
using CRM.Medical.Application.Exceptions;

namespace CRM.Medical.Infrastructure.Authorization;

internal sealed class AccessPolicyConditionParser : IAccessPolicyConditionParser
{
    public AccessConditionNode? Parse(JsonDocument? condition)
    {
        if (condition is null)
            return null;
        return ParseElement(condition.RootElement);
    }

    private static AccessConditionNode ParseElement(JsonElement element)
    {
        if (element.TryGetProperty("collectionAny", out var anyNode))
        {
            var path = anyNode.GetProperty("path").GetString()
                ?? throw new ApplicationBadRequestException("collectionAny.path is required.");
            var child = ParseElement(anyNode.GetProperty("condition"));
            return new AccessConditionCollectionAny(path, child);
        }

        var hasField = element.TryGetProperty("field", out var field);
        var hasOperator = element.TryGetProperty("operator", out var op);
        if (hasField && hasOperator)
        {
            JsonElement? value = element.TryGetProperty("value", out var v) ? v : null;
            return new AccessConditionPredicate(
                field.GetString() ?? throw new ApplicationBadRequestException("field is required."),
                op.GetString() ?? throw new ApplicationBadRequestException("operator is required."),
                value);
        }

        var all = element.TryGetProperty("all", out var allNode)
            ? allNode.EnumerateArray().Select(ParseElement).ToList()
            : [];
        var any = element.TryGetProperty("any", out var anyItems)
            ? anyItems.EnumerateArray().Select(ParseElement).ToList()
            : [];

        return new AccessConditionGroup(all, any);
    }
}
