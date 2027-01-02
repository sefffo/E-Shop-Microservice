namespace Basket.API.Models;

public class ShoppingCartItem
{
    public string Color { get; set; } = default!;
    public Guid ProductId { get; set; } = default!;
    public string ProductName { get; set; } = default!;
    public decimal Price { get; set; } = default!;
    public int Quantity { get; set; } = default!;
    
    //navigational property
    /*public ShoppingCart ShoppingCart { get; set; } = default!; ==> only if using EF core*/
    
}