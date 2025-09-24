namespace BlazingPizzaSite.Models;

public class CartItem
{
    public Pizza Pizza { get; set; } = new();
    public int Quantity { get; set; } = 1;
    public decimal TotalPrice => Pizza.Price * Quantity;
}

public class ShoppingCart
{
    public List<CartItem> Items { get; set; } = new();
    
    public decimal TotalAmount => Items.Sum(item => item.TotalPrice);
    
    public int TotalItems => Items.Sum(item => item.Quantity);
    
    public void AddItem(Pizza pizza, int quantity = 1)
    {
        var existingItem = Items.FirstOrDefault(item => item.Pizza.Id == pizza.Id);
        if (existingItem != null)
        {
            existingItem.Quantity += quantity;
        }
        else
        {
            Items.Add(new CartItem { Pizza = pizza, Quantity = quantity });
        }
    }
    
    public void RemoveItem(int pizzaId)
    {
        Items.RemoveAll(item => item.Pizza.Id == pizzaId);
    }
    
    public void UpdateQuantity(int pizzaId, int newQuantity)
    {
        var item = Items.FirstOrDefault(item => item.Pizza.Id == pizzaId);
        if (item != null)
        {
            if (newQuantity <= 0)
                RemoveItem(pizzaId);
            else
                item.Quantity = newQuantity;
        }
    }
    
    public void Clear()
    {
        Items.Clear();
    }
}