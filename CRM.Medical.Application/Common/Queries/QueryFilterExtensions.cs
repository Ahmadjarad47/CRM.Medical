using System.Linq.Expressions;
using CRM.Medical.Application.Common.Responses;

namespace CRM.Medical.Application.Common.Queries;

public static class QueryFilterExtensions
{
    public static IQueryable<T> ApplyPagination<T>(this IQueryable<T> query, int page, int pageSize)
    {
        var (normalizedPage, normalizedPageSize) = PaginationDefaults.Normalize(page, pageSize);
        return query
            .Skip((normalizedPage - 1) * normalizedPageSize)
            .Take(normalizedPageSize);
    }

    public static IQueryable<T> ApplyAdvancedSearch<T>(
        this IQueryable<T> query,
        string? search,
        IReadOnlyDictionary<string, Expression<Func<T, string?>>> fieldSelectors,
        params Expression<Func<T, string?>>[] defaultSelectors)
        => query.ApplyAdvancedSearch(search, fieldSelectors, exactFieldSelectors: null, defaultExactSelector: null, defaultSelectors);

    public static IQueryable<T> ApplyAdvancedSearch<T>(
        this IQueryable<T> query,
        string? search,
        IReadOnlyDictionary<string, Expression<Func<T, string?>>> fieldSelectors,
        IReadOnlyDictionary<string, Func<string, Expression<Func<T, bool>>?>>? exactFieldSelectors,
        Func<string, Expression<Func<T, bool>>?>? defaultExactSelector,
        params Expression<Func<T, string?>>[] defaultSelectors)
    {
        if (string.IsNullOrWhiteSpace(search))
            return query;

        var tokens = SearchTextParser.ParseSearch(search);
        if (tokens.Count == 0)
            return query;

        var parameter = Expression.Parameter(typeof(T), "x");
        Expression? combined = null;

        foreach (var token in tokens)
        {
            var tokenValue = token.Value.Trim().ToLowerInvariant();
            if (string.IsNullOrEmpty(tokenValue))
                continue;

            var selectorSet = ResolveSelectors(token.Field, fieldSelectors, defaultSelectors);
            var exactPredicateSet = ResolveExactPredicates(token.Field, tokenValue, exactFieldSelectors, defaultExactSelector);

            if (selectorSet.Count == 0 && exactPredicateSet.Count == 0)
                continue;

            Expression? orPredicate = null;
            foreach (var selector in selectorSet)
            {
                var selectorBody = SearchExpressions.ReplaceParameter(selector.Body, selector.Parameters[0], parameter);
                var notNull = Expression.NotEqual(selectorBody, Expression.Constant(null, typeof(string)));
                var lowered = Expression.Call(selectorBody, typeof(string).GetMethod(nameof(string.ToLower), Type.EmptyTypes)!);
                var contains = SearchExpressions.BuildWildcardContainsExpression(lowered, tokenValue);
                var fieldPredicate = Expression.AndAlso(notNull, contains);
                orPredicate = orPredicate is null ? fieldPredicate : Expression.OrElse(orPredicate, fieldPredicate);
            }

            foreach (var exactPredicate in exactPredicateSet)
            {
                var predicateBody = SearchExpressions.ReplaceParameter(exactPredicate.Body, exactPredicate.Parameters[0], parameter);
                orPredicate = orPredicate is null ? predicateBody : Expression.OrElse(orPredicate, predicateBody);
            }

            if (orPredicate is null)
                continue;

            var termPredicate = token.IsNegative ? Expression.Not(orPredicate) : orPredicate;
            combined = combined is null ? termPredicate : Expression.AndAlso(combined, termPredicate);
        }

        if (combined is null)
            return query;

        var lambda = Expression.Lambda<Func<T, bool>>(combined, parameter);
        return query.Where(lambda);
    }

    private static IReadOnlyList<Expression<Func<T, string?>>> ResolveSelectors<T>(
        string? field,
        IReadOnlyDictionary<string, Expression<Func<T, string?>>> fieldSelectors,
        Expression<Func<T, string?>>[] defaultSelectors)
    {
        if (field is null)
            return defaultSelectors;

        if (fieldSelectors.TryGetValue(field.ToLowerInvariant(), out var selector))
            return [selector];

        return [];
    }

    private static IReadOnlyList<Expression<Func<T, bool>>> ResolveExactPredicates<T>(
        string? field,
        string tokenValue,
        IReadOnlyDictionary<string, Func<string, Expression<Func<T, bool>>?>>? exactFieldSelectors,
        Func<string, Expression<Func<T, bool>>?>? defaultExactSelector)
    {
        if (field is null)
        {
            var defaultPredicate = defaultExactSelector?.Invoke(tokenValue);
            return defaultPredicate is null ? [] : [defaultPredicate];
        }

        if (exactFieldSelectors is null)
            return [];

        if (exactFieldSelectors.TryGetValue(field.ToLowerInvariant(), out var factory))
        {
            var predicate = factory(tokenValue);
            return predicate is null ? [] : [predicate];
        }

        return [];
    }
}
