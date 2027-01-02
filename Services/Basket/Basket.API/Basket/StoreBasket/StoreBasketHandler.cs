using Basket.API.Models;
using Building_Blocks.CQRS;
using Building_Blocks.SharedResponse;
using FluentValidation;

namespace Basket.API.Basket.StoreBasket;

public record StoreBasketCommand(ShoppingCart shoppingCart):ICommand<StoreBasketCommandResult>;

public record StoreBasketCommandResult(Result<bool> IsSuccess);

public class StoreBasketCommandValidator : AbstractValidator<StoreBasketCommand>
{
    public StoreBasketCommandValidator()
    {
        RuleFor(x => x.shoppingCart).NotNull().WithMessage("Shopping cart is required");
        RuleFor(x => x.shoppingCart.Items).NotEmpty().WithMessage("Shopping cart items are required");
        RuleFor(x=>x.shoppingCart.UserName).NotNull().WithMessage("Shopping cart user name is required");
    }
}

public class StoreCommandBasketHandler : ICommandHandler<StoreBasketCommand,StoreBasketCommandResult>
{
    public Task<StoreBasketCommandResult> Handle(StoreBasketCommand command, CancellationToken cancellationToken)
    {
        ShoppingCart shoppingCart = command.shoppingCart; // get the cart from the command
        //TODO the save to the DB
        //TODO the cache
        return default;
    }
}