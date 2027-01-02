using Basket.API.Models;
using Building_Blocks.CQRS;
using Building_Blocks.SharedResponse;

namespace Basket.API.Basket.GetBasket;

public record GetBasketQuery(string UserName) : IQuery<Result<GetBasketResult>>;

public record GetBasketResult(ShoppingCart shoppingCart);

public class GetBasketQueryHandler : IQueryHandler<GetBasketQuery, Result<GetBasketResult>>
{
    public Task<Result<GetBasketResult>> Handle(GetBasketQuery request, CancellationToken cancellationToken)
    {
        //get from the repo 
        return default;
    }
}