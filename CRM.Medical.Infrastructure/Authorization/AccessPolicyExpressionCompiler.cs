using System.Linq.Expressions;
using System.Text.Json;
using CRM.Medical.Application.Authorization;
using CRM.Medical.Application.Exceptions;
using static CRM.Medical.Infrastructure.Authorization.AccessPolicyExpressionOperators;

namespace CRM.Medical.Infrastructure.Authorization;

/// <summary>Turns a parsed policy condition into a LINQ expression EF Core can translate to SQL.</summary>
internal sealed class AccessPolicyExpressionCompiler(IAccessPolicyRuntimeTokenResolver tokenResolver)
    : IAccessPolicyExpressionCompiler
{
    public Expression<Func<TEntity, bool>> Compile<TEntity>(AccessConditionNode? condition, CurrentSubjectContext subject)
    {
        var parameter = Expression.Parameter(typeof(TEntity), "e");
        var body = Build(condition, parameter, subject) ?? Expression.Constant(true);
        return Expression.Lambda<Func<TEntity, bool>>(body, parameter);
    }

    private Expression? Build(AccessConditionNode? node, Expression parameter, CurrentSubjectContext subject)
    {
        return node switch
        {
            null => Expression.Constant(true),
            AccessConditionGroup g => BuildGroup(g, parameter, subject),
            AccessConditionPredicate p => BuildPredicate(p, parameter, subject),
            AccessConditionCollectionAny c => BuildCollectionAny(c, parameter, subject),
            _ => throw new ApplicationBadRequestException("Unsupported condition node.")
        };
    }

    private Expression BuildGroup(AccessConditionGroup group, Expression parameter, CurrentSubjectContext subject)
    {
        Expression? allExpr = null;
        foreach (var node in group.All)
        {
            var expr = Build(node, parameter, subject);
            allExpr = allExpr is null ? expr : Expression.AndAlso(allExpr, expr!);
        }

        Expression? anyExpr = null;
        foreach (var node in group.Any)
        {
            var expr = Build(node, parameter, subject);
            anyExpr = anyExpr is null ? expr : Expression.OrElse(anyExpr, expr!);
        }

        if (allExpr is null && anyExpr is null)
            return Expression.Constant(true);
        if (allExpr is null)
            return anyExpr!;
        if (anyExpr is null)
            return allExpr;
        return Expression.AndAlso(allExpr, anyExpr);
    }

    private Expression BuildCollectionAny(AccessConditionCollectionAny condition, Expression parameter, CurrentSubjectContext subject)
    {
        var collectionExpr = ResolveMember(parameter, condition.Path);
        var elementType = collectionExpr.Type.GetGenericArguments().First();
        var elementParam = Expression.Parameter(elementType, "x");
        var nestedExpr = Build(condition.Condition, elementParam, subject) ?? Expression.Constant(true);
        var lambda = Expression.Lambda(nestedExpr, elementParam);
        return Expression.Call(
            typeof(Enumerable),
            nameof(Enumerable.Any),
            [elementType],
            collectionExpr,
            lambda);
    }

    private Expression BuildPredicate(AccessConditionPredicate predicate, Expression parameter, CurrentSubjectContext subject)
    {
        var left = ResolveMember(parameter, predicate.Field);
        var op = predicate.Operator.ToLowerInvariant();
        var rawValue = ResolveValue(predicate.Value, subject);

        if (op is "isnull")
            return Expression.Equal(left, Expression.Constant(null, left.Type));
        if (op is "notnull")
            return Expression.NotEqual(left, Expression.Constant(null, left.Type));

        return op switch
        {
            "eq" => Expression.Equal(left, BuildConstant(left.Type, rawValue)),
            "neq" => Expression.NotEqual(left, BuildConstant(left.Type, rawValue)),
            "gt" => Expression.GreaterThan(left, BuildConstant(left.Type, rawValue)),
            "gte" => Expression.GreaterThanOrEqual(left, BuildConstant(left.Type, rawValue)),
            "lt" => Expression.LessThan(left, BuildConstant(left.Type, rawValue)),
            "lte" => Expression.LessThanOrEqual(left, BuildConstant(left.Type, rawValue)),
            "in" => BuildIn(left, rawValue, negate: false),
            "nin" => BuildIn(left, rawValue, negate: true),
            "contains" => BuildContains(left, rawValue),
            "startswith" => Expression.Call(left, typeof(string).GetMethod(nameof(string.StartsWith), [typeof(string)])!, BuildConstant(left.Type, rawValue)),
            "endswith" => Expression.Call(left, typeof(string).GetMethod(nameof(string.EndsWith), [typeof(string)])!, BuildConstant(left.Type, rawValue)),
            _ => throw new ApplicationBadRequestException($"Operator '{predicate.Operator}' is not supported for expression compilation.")
        };
    }

    private object? ResolveValue(JsonElement? element, CurrentSubjectContext subject)
    {
        if (element is null)
            return null;

        return ResolveElementValue(element.Value, subject);
    }

    private object? ResolveElementValue(JsonElement element, CurrentSubjectContext subject)
    {
        if (element.ValueKind == JsonValueKind.String)
        {
            var value = element.GetString();
            if (!string.IsNullOrWhiteSpace(value) && value.StartsWith('@'))
                return tokenResolver.Resolve(value, subject);
            return value;
        }
        return element.ValueKind switch
        {
            JsonValueKind.Number when element.TryGetInt64(out var i) => i,
            JsonValueKind.Number => element.GetDouble(),
            JsonValueKind.Array => element.EnumerateArray().Select(x => ResolveElementValue(x, subject)).ToArray(),
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            _ => null
        };
    }
}
