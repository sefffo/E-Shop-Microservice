using Building_Blocks.Extensions;
using Bulding_Blocks.Pagination;
using Carter;
using Mapster;
using MediatR;

namespace Catalog.APi.Product.GetProducts;

// later we gonna modify on the request when we add specification pattern

public record GetProductsResponse(
    PaginatedResult<Models.Product> Products
);

public class GetProductsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/products", async ([AsParameters]PaginationRequest request,ISender sender, CancellationToken cancellationToken) =>
            {
                var result = await sender.Send(
                    //adding the default way to return the data now 
                    new GetProductQuery(request), cancellationToken
                );

                return result.ToHttpResult(value => Results.Ok(new GetProductsResponse(value.Products)));
            })
            .WithTags("Product")
            .WithName("GetProducts")
            .WithDescription("Get all products")
            .Produces<GetProductsResponse>(StatusCodes.Status200OK)
            .ProducesValidationProblem(StatusCodes.Status422UnprocessableEntity);
    }
}
