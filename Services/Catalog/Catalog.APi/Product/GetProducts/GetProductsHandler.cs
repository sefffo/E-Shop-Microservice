using Building_Blocks.SharedResponse;
using Building_Blocks.CQRS;
using Bulding_Blocks.Pagination;
using Mapster;
using Marten;

namespace Catalog.APi.Product.GetProducts;


// the query now must have pagination, from the endpoint  
public record GetProductQuery(PaginationRequest Pagination) : IQuery<Result<GetProductsResult>>;

public record GetProductsResult(
    PaginatedResult<Models.Product> Products
);

internal class GetProductsQueryHandler(IQuerySession session) : IQueryHandler<GetProductQuery, Result<GetProductsResult>>
{
    public async Task<Result<GetProductsResult>> Handle(GetProductQuery Query, CancellationToken cancellationToken)
    {
        var products = await session.Query<Models.Product>()
            .OrderBy(p => p.Name) // Ensures consistent page order
            .PaginateAsync(Query.Pagination, cancellationToken); // the marten extenstion way 
        return new GetProductsResult(products);
    }
}