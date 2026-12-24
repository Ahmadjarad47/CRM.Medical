using System.Linq.Expressions;

namespace CRM.Medical.Infrastructure.Common;

internal static class SearchPredicates
{
    /// <summary>Builds the predicate when the search token is a number; otherwise the token does not apply.</summary>
    public static Expression<Func<TEntity, bool>>? WhenInt<TEntity>(
        string token,
        Func<int, Expression<Func<TEntity, bool>>> predicate) =>
        int.TryParse(token, out var value) ? predicate(value) : null;
}
