using Basket.API.Models;
using Building_Blocks.SharedResponse;
using Carter;
using Mapster;
using MediatR;

namespace Basket.API.Basket.StoreBasket;



public record StoreBasketRequest(ShoppingCart shoppingCart);
public record StoreBasketResponse(string UserName);

public class StoreBasketEndpoint :ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/basket", async (StoreBasketRequest request,ISender sender) =>
        {
            //adabt the upcoming req to our command
            var command = request.Adapt<StoreBasketCommand>();
            var result = await sender.Send(command);
            var response =result.Adapt<StoreBasketResponse>();
            return Results.Created($"/basket/{response.UserName}",response);
        }).WithTags("Basket")
        .WithName("Store Basket")
        .WithDescription("Store basket")
        .Produces(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest);
    }

  
}