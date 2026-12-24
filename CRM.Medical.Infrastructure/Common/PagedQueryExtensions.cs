using CRM.Medical.Application.Common.Queries;
using CRM.Medical.Application.Common.Responses;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.Common;

internal static class PagedQueryExtensions
{
    /// <summary>Counts, loads one page of an already ordered query and maps the loaded rows.</summary>
    public static async Task<PagedResult<TDto>> ToPagedResultAsync<TEntity, TDto>(
        this IQueryable<TEntity> orderedQuery,
        int page,
        int pageSize,
        Func<TEntity, TDto> map,
        CancellationToken cancellationToken)
    {
        var (normalizedPage, normalizedPageSize) = PaginationDefaults.Normalize(page, pageSize);
        var totalCount = await orderedQuery.CountAsync(cancellationToken);
        var rows = await orderedQuery
            .ApplyPagination(normalizedPage, normalizedPageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<TDto>
        {
            Items = rows.Select(map).ToList(),
            Page = normalizedPage,
            PageSize = normalizedPageSize,
            TotalCount = totalCount
        };
    }
}
