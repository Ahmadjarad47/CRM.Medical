using System.Linq.Expressions;

namespace CRM.Medical.Application.Common.Queries;

/// <summary>Builds the case-insensitive "contains" expressions EF Core turns into SQL.</summary>
internal static class SearchExpressions
{
    public static Expression BuildWildcardContainsExpression(Expression loweredField, string token)
    {
        var pieces = token.Split('*', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (pieces.Length == 0)
            return Expression.Constant(true);

        Expression? expression = null;
        foreach (var piece in pieces)
        {
            var contains = Expression.Call(
                loweredField,
                typeof(string).GetMethod(nameof(string.Contains), [typeof(string)])!,
                Expression.Constant(piece));

            expression = expression is null ? contains : Expression.AndAlso(expression, contains);
        }

        return expression ?? Expression.Constant(true);
    }

    public static Expression ReplaceParameter(Expression expression, ParameterExpression oldParameter, ParameterExpression newParameter) =>
        new ReplaceParameterVisitor(oldParameter, newParameter).Visit(expression)!;

    private sealed class ReplaceParameterVisitor(ParameterExpression oldParameter, ParameterExpression newParameter)
        : ExpressionVisitor
    {
        protected override Expression VisitParameter(ParameterExpression node) =>
            node == oldParameter ? newParameter : base.VisitParameter(node);
    }
}
