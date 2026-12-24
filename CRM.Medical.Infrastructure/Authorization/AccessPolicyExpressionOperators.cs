using System.Linq.Expressions;
using System.Reflection;
using CRM.Medical.Application.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.Authorization;

/// <summary>Expression building blocks for the policy operators.</summary>
internal static class AccessPolicyExpressionOperators
{
    internal static Expression ResolveMember(Expression root, string path)
    {
        Expression current = root;
        foreach (var segment in path.Split('.', StringSplitOptions.RemoveEmptyEntries))
        {
            var property = current.Type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .FirstOrDefault(p => string.Equals(p.Name, segment, StringComparison.OrdinalIgnoreCase))
                ?? throw new ApplicationBadRequestException($"Field path '{path}' was not found.");
            current = Expression.Property(current, property);
        }
        return current;
    }

    internal static ConstantExpression BuildConstant(Type targetType, object? rawValue) =>
        Expression.Constant(ChangeType(rawValue, Nullable.GetUnderlyingType(targetType) ?? targetType), targetType);

    internal static Expression BuildContains(Expression left, object? rawValue)
    {
        if (left.Type == typeof(string))
        {
            var constant = Expression.Constant(rawValue?.ToString() ?? string.Empty, typeof(string));
            return Expression.Call(left, typeof(string).GetMethod(nameof(string.Contains), [typeof(string)])!, constant);
        }

        var elementType = left.Type.IsGenericType ? left.Type.GetGenericArguments()[0] : typeof(object);
        var value = Expression.Constant(ChangeType(rawValue, elementType), elementType);
        return Expression.Call(typeof(Enumerable), nameof(Enumerable.Contains), [elementType], left, value);
    }

    internal static Expression BuildIn(Expression left, object? rawValue, bool negate)
    {
        var values = rawValue switch
        {
            null => [],
            IEnumerable<string> s => s.ToArray(),
            IEnumerable<object?> o => o.Select(x => x?.ToString() ?? string.Empty).ToArray(),
            _ => [rawValue.ToString() ?? string.Empty]
        };

        var elementType = Nullable.GetUnderlyingType(left.Type) ?? left.Type;
        var casted = values.Select(x => ChangeType(x, elementType)).ToArray();
        // Built with the member's own type so that nullable columns (int?, Guid?, ...) work too.
        var list = Array.CreateInstance(left.Type, casted.Length);
        for (var i = 0; i < casted.Length; i++)
            list.SetValue(casted[i], i);
        var contains = Expression.Call(typeof(Enumerable), nameof(Enumerable.Contains), [left.Type], Expression.Constant(list), left);
        return negate ? Expression.Not(contains) : contains;
    }

    private static object? ChangeType(object? value, Type targetType)
    {
        if (value is null)
            return null;
        if (targetType.IsAssignableFrom(value.GetType()))
            return value;
        if (targetType.IsEnum)
            return Enum.Parse(targetType, value.ToString()!, true);
        return Convert.ChangeType(value, targetType);
    }
}
