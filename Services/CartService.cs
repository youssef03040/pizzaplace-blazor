using BlazingPizzaSite.Models;

namespace BlazingPizzaSite.Services;

public interface ICartService
{
    event Action? OnCartUpdated;
    ShoppingCart GetCart();
    void AddToCart(Pizza pizza, int quantity = 1);
    void RemoveFromCart(int pizzaId);
    void UpdateQuantity(int pizzaId, int quantity);
    void ClearCart();
    decimal GetTotal();
    int GetItemCount();
}

public class CartService : ICartService
{
    private readonly ShoppingCart _cart = new();
    
    public event Action? OnCartUpdated;
    
    public ShoppingCart GetCart() => _cart;
    
    public void AddToCart(Pizza pizza, int quantity = 1)
    {
        _cart.AddItem(pizza, quantity);
        OnCartUpdated?.Invoke();
    }
    
    public void RemoveFromCart(int pizzaId)
    {
        _cart.RemoveItem(pizzaId);
        OnCartUpdated?.Invoke();
    }
    
    public void UpdateQuantity(int pizzaId, int quantity)
    {
        _cart.UpdateQuantity(pizzaId, quantity);
        OnCartUpdated?.Invoke();
    }
    
    public void ClearCart()
    {
        _cart.Clear();
        OnCartUpdated?.Invoke();
    }
    
    public decimal GetTotal() => _cart.TotalAmount;
    
    public int GetItemCount() => _cart.TotalItems;
}