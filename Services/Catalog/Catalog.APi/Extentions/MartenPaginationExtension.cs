using Marten.Pagination;

namespace Bulding_Blocks.Pagination;
public static class MartenPaginationExtension
{
    public static async Task<PaginatedResult<TEntity>> PaginateAsync<TEntity>(this IQueryable<TEntity> query,
        PaginationRequest request, CancellationToken ct, int maxPageSize = 50) where TEntity : class
    {
        var pageNumber = request.pageNumber < 1 ? 1 : request.pageNumber;
        var pageSize = Math.Clamp(request.pageSize, 1, maxPageSize);

        var pagedList = await query.ToPagedListAsync(pageNumber, pageSize, ct);
        return new PaginatedResult<TEntity>(
            (int)pagedList.PageNumber,
            (int)pagedList.PageSize,
            pagedList.TotalItemCount,
            pagedList);
    }
}