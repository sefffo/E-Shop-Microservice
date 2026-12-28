namespace Bulding_Blocks.Pagination;

// we gotta start first that we need the request from the user
public record PaginationRequest(int pageNumber = 1, int pageSize = 10);
// then the real pagination logic 
// this prams are the ones needed by marten 
public record PaginatedResult<TEntity>(
    int PageNumber,
    int PageSize,
    long TotalCount,
    IEnumerable<TEntity> Data) where TEntity : class
{
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;
}
